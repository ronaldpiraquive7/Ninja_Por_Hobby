using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace Ninja_Por_Hobby
{
    public sealed class Enemy : IDisposable
    {
        private const int FrameSize = 32;
        private const float AnimationFramesPerSecond = 8f;
        private readonly Dictionary<CharacterState, Texture2D> spriteSheets = new();

        private float animationTime;
        private int animationFrame;

        public Vector2 Position { get; set; }
        public float MovementSpeed { get; set; } = 100f;
        public float DetectionRange { get; set; } = 260f;
        public int Health { get; private set; } = 100;
        public bool IsAlive => Health > 0;
        public CharacterState State { get; private set; } = CharacterState.Idle;
        public CharacterDirection Direction { get; private set; } = CharacterDirection.Down;

        public Enemy(Vector2 startingPosition, string spriteFolder = "Sprite_Sheets/Character/Main")
        {
            Position = startingPosition;
            LoadSpriteSheets(spriteFolder);
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0)
            {
                return;
            }

            Health = Math.Max(0, Health - amount);
            SetState(!IsAlive ? CharacterState.Death : CharacterState.Hit);
        }

        public void SetState(CharacterState state)
        {
            if (State == state)
            {
                return;
            }

            State = state;
            animationFrame = 0;
            animationTime = 0f;
        }

        internal void Update(
            float deltaTime,
            Vector2 playerPosition,
            IReadOnlyList<Enemy> allEnemies,
            Stage stage,
            Vector2 stageOrigin)
        {
            AdvanceAnimation(deltaTime);

            if (!IsAlive)
            {
                return;
            }

            var toPlayer = playerPosition - Position;
            var distance = toPlayer.Length();

            var separation = Vector2.Zero;
            const float minSeparation = 44f;

            foreach (var other in allEnemies)
            {
                if (ReferenceEquals(other, this) || !other.IsAlive)
                {
                    continue;
                }

                var away = Position - other.Position;
                var distToOther = away.Length();

                if (distToOther < minSeparation)
                {
                    var pushDir = distToOther > 0.001f
                        ? away / distToOther
                        : new Vector2(1f, 0f);

                    separation += pushDir * ((minSeparation - distToOther) / minSeparation);
                }
            }

            var moveDirection = Vector2.Zero;

            if (distance > 36f && distance <= DetectionRange)
            {
                moveDirection += Vector2.Normalize(toPlayer);
            }

            if (separation != Vector2.Zero)
            {
                moveDirection += separation * 1.25f;
            }

            if (moveDirection != Vector2.Zero)
            {
                moveDirection = Vector2.Normalize(moveDirection);

                Direction = Math.Abs(moveDirection.X) > Math.Abs(moveDirection.Y)
                    ? moveDirection.X < 0 ? CharacterDirection.Left : CharacterDirection.Right
                    : moveDirection.Y < 0 ? CharacterDirection.Up : CharacterDirection.Down;

                var horizontalPos = Position + new Vector2(moveDirection.X * MovementSpeed * deltaTime, 0);
                if (!stage.Collides(GetCollisionBounds(horizontalPos), stageOrigin))
                {
                    Position = horizontalPos;
                }

                var verticalPos = Position + new Vector2(0, moveDirection.Y * MovementSpeed * deltaTime);
                if (!stage.Collides(GetCollisionBounds(verticalPos), stageOrigin))
                {
                    Position = verticalPos;
                }

                SetState(CharacterState.Walk);
            }
            else
            {
                SetState(CharacterState.Idle);
            }
        }

        private static Rectangle GetCollisionBounds(Vector2 position)
        {
            return new Rectangle(position.X + 20, position.Y + 44, 24, 16);
        }

        public void Draw()
        {
            if (!spriteSheets.TryGetValue(State, out var texture) &&
                !spriteSheets.TryGetValue(CharacterState.Idle, out texture))
            {
                return;
            }

            if (texture.Id == 0)
            {
                Raylib.DrawRectangle((int)Position.X + 16, (int)Position.Y + 16, 32, 32, Color.Red);
                return;
            }

            var frameCount = Math.Max(1, texture.Height / FrameSize);
            var safeFrame = Math.Clamp(animationFrame, 0, frameCount - 1);
            var directionColumn = Math.Min((int)Direction, Math.Max(0, texture.Width / FrameSize - 1));

            var source = new Rectangle(directionColumn * FrameSize, safeFrame * FrameSize, FrameSize, FrameSize);
            var dest = new Rectangle(Position.X, Position.Y, FrameSize * 2, FrameSize * 2);

            Raylib.DrawTexturePro(texture, source, dest, Vector2.Zero, 0f, Color.Red);
        }

        public void Dispose()
        {
            foreach (var texture in spriteSheets.Values)
            {
                if (texture.Id != 0)
                {
                    Raylib.UnloadTexture(texture);
                }
            }

            spriteSheets.Clear();
        }

        private void LoadSpriteSheets(string folder)
        {
            LoadIfExists(CharacterState.Idle, $"{folder}/Idle.png");
            LoadIfExists(CharacterState.Walk, $"{folder}/Walk.png");
            LoadIfExists(CharacterState.Hit, $"{folder}/Hit.png");
            LoadIfExists(CharacterState.Death, $"{folder}/Dead.png");
        }

        private void LoadIfExists(CharacterState state, string path)
        {
            if (System.IO.File.Exists(path))
            {
                spriteSheets[state] = Raylib.LoadTexture(path);
            }
        }

        private void AdvanceAnimation(float deltaTime)
        {
            if (!spriteSheets.TryGetValue(State, out var texture) || texture.Id == 0)
            {
                return;
            }

            var frameCount = Math.Max(1, texture.Height / FrameSize);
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
    }
}