using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace Ninja_Por_Hobby
{
    // Estados numerados segun la lista de animaciones del personaje.
    public enum CharacterState
    {
        Idle = 1,
        Walk = 2,
        Jump = 3,
        Attack = 4,
        Roll = 5,
        Swim = 6,
        Item = 7,
        Pickup = 8,
        Push = 9,
        Climb = 10,
        Hit = 11,
        Death = 12
    }

    // El orden coincide con las columnas del spritesheet: abajo, arriba, izquierda, derecha.
    public enum CharacterDirection
    {
        Down,
        Up,
        Left,
        Right
    }

    // Gestiona posicion, entrada del jugador, estado y animacion; libera las hojas de sprites al terminar.
    public sealed class Character : IDisposable
    {
        private const int FrameSize = 32;
        private const float AnimationFramesPerSecond = 8f;
        private const float RollSpeedMultiplier = 2.5f;
        private const float RollDuration = 0.275f;
        private readonly Dictionary<CharacterState, Texture2D> spriteSheets = new();
        private float animationTime;
        private int animationFrame;
        private float rollTimer;
        private bool isRolling;

        public Vector2 Position { get; set; }
        public float MovementSpeed { get; set; } = 160f;
        public CharacterState State { get; private set; } = CharacterState.Idle;
        public CharacterDirection Direction { get; private set; } = CharacterDirection.Down;

        public Character(Vector2 startingPosition)
        {
            Position = startingPosition;
            LoadSpriteSheets();
        }

        // Permite que otros sistemas cambien la animacion (por ejemplo, un NPC o un sistema de combate).
        public void SetState(CharacterState state)
        {
            if (!Enum.IsDefined(state))
            {
                throw new ArgumentOutOfRangeException(nameof(state));
            }

            if (State == state)
            {
                return;
            }

            State = state;
            ResetAnimation();
        }

        public void SetDirection(CharacterDirection direction)
        {
            if (!Enum.IsDefined(direction))
            {
                throw new ArgumentOutOfRangeException(nameof(direction));
            }

            Direction = direction;
            ResetAnimation();
        }

        // Lee WASD, mueve al jugador separando ejes para deslizarse por paredes y avanza la animacion.
        internal void Update(float deltaTime, Stage stage, Vector2 stageOrigin)
        {
            var movement = Vector2.Zero;

            if (Raylib.IsKeyDown(KeyboardKey.W)) movement.Y -= 1;
            if (Raylib.IsKeyDown(KeyboardKey.S)) movement.Y += 1;
            if (Raylib.IsKeyDown(KeyboardKey.A)) movement.X -= 1;
            if (Raylib.IsKeyDown(KeyboardKey.D)) movement.X += 1;

            var isMoving = movement != Vector2.Zero;

            // Detectar tecla Q para activar el roll (solo si está en movimiento)
            if (Raylib.IsKeyPressed(KeyboardKey.Q) && isMoving && !isRolling)
            {
                isRolling = true;
                rollTimer = 0f;
                SetState(CharacterState.Roll);
            }

            // Actualizar el temporizador del roll
            if (isRolling)
            {
                rollTimer += deltaTime;
                if (rollTimer >= RollDuration)
                {
                    isRolling = false;
                    rollTimer = 0f;
                    // Cambiar inmediatamente al estado correcto después del roll
                    SetState(isMoving ? CharacterState.Walk : CharacterState.Idle);
                }
            }

            if (isMoving)
            {
                movement = Vector2.Normalize(movement);
                Direction = Math.Abs(movement.X) > Math.Abs(movement.Y)
                    ? movement.X < 0 ? CharacterDirection.Left : CharacterDirection.Right
                    : movement.Y < 0 ? CharacterDirection.Up : CharacterDirection.Down;

                // Usar velocidad multiplicada durante el roll, velocidad normal de lo contrario
                var speed = isRolling ? MovementSpeed * RollSpeedMultiplier : MovementSpeed;

                var horizontalPosition = Position + new Vector2(movement.X * speed * deltaTime, 0);
                if (!stage.Collides(GetCollisionBounds(horizontalPosition), stageOrigin))
                {
                    Position = horizontalPosition;
                }

                var verticalPosition = Position + new Vector2(0, movement.Y * speed * deltaTime);
                if (!stage.Collides(GetCollisionBounds(verticalPosition), stageOrigin))
                {
                    Position = verticalPosition;
                }
            }

            // Cambiar estado si no está en roll
            if (!isRolling && State is CharacterState.Idle or CharacterState.Walk)
            {
                SetState(isMoving ? CharacterState.Walk : CharacterState.Idle);
            }

            AdvanceAnimation(deltaTime);
        }

        // Hitbox reducida a los pies/cuerpo inferior para que el sprite pueda acercarse a paredes visuales.
        private static Rectangle GetCollisionBounds(Vector2 position)
        {
            return new Rectangle(position.X + 20, position.Y + 44, 24, 16);
        }

        // Selecciona la columna de direccion y la fila del frame actual, y dibuja el frame ampliado.
        public void Draw()
        {
            var texture = spriteSheets[State];
            var frameCount = Math.Max(1, texture.Height / FrameSize);
            var directionColumn = Math.Min((int)Direction, Math.Max(0, texture.Width / FrameSize - 1));
            var source = new Rectangle(directionColumn * FrameSize, animationFrame * FrameSize, FrameSize, FrameSize);
            var dest = new Rectangle(Position.X, Position.Y, FrameSize * 2, FrameSize * 2);
            Raylib.DrawTexturePro(texture, source, dest, Vector2.Zero, 0f, Color.White);
        }

        public void Dispose()
        {
            foreach (var texture in spriteSheets.Values)
            {
                Raylib.UnloadTexture(texture);
            }

            spriteSheets.Clear();
        }

        // Carga una hoja por estado; cada celda de todas las hojas mide 32x32 pixeles.
        private void LoadSpriteSheets()
        {
            spriteSheets.Add(CharacterState.Idle, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Idle.png"));
            spriteSheets.Add(CharacterState.Walk, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Walk.png"));
            spriteSheets.Add(CharacterState.Jump, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Jump.png"));
            spriteSheets.Add(CharacterState.Attack, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Attack.png"));
            spriteSheets.Add(CharacterState.Roll, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Roll.png"));
            spriteSheets.Add(CharacterState.Swim, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Swim.png"));
            spriteSheets.Add(CharacterState.Item, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Item.png"));
            spriteSheets.Add(CharacterState.Pickup, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Pickup.png"));
            spriteSheets.Add(CharacterState.Push, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Push.png"));
            spriteSheets.Add(CharacterState.Climb, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Climb.png"));
            spriteSheets.Add(CharacterState.Hit, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Hit.png"));
            spriteSheets.Add(CharacterState.Death, Raylib.LoadTexture("Sprite_Sheets/Character/Main/Dead.png"));
        }

        // Cambia de fila cada intervalo; la animacion de muerte se detiene en su ultimo frame.
        private void AdvanceAnimation(float deltaTime)
        {
            var frameCount = Math.Max(1, spriteSheets[State].Height / FrameSize);
            if (frameCount <= 1 || (State == CharacterState.Death && animationFrame == frameCount - 1))
            {
                return;
            }

            animationTime += deltaTime;
            var frameDuration = 1f / AnimationFramesPerSecond;
            while (animationTime >= frameDuration)
            {
                animationTime -= frameDuration;
                animationFrame = (animationFrame + 1) % frameCount;
            }
        }

        private void ResetAnimation()
        {
            animationFrame = 0;
            animationTime = 0;
        }













    }
}
