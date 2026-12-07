using System.Collections.Generic;
using System.Numerics;
using Ninja_Por_Hobby;
using Raylib_cs;

public class Main_Loop
{
    private const int ScreenWidth = 1600;
    private const int ScreenHeight = 850;

    public static void Main()
    {
        Raylib.InitWindow(ScreenWidth, ScreenHeight, "Ninja Por Hobby");
        Raylib.SetTargetFPS(60);

        var enemies = new List<Enemy>();

        try
        {
            using var mapa = new Mapa(ScreenWidth, ScreenHeight);
            using var character = new Character(new Vector2(ScreenWidth / 2f, ScreenHeight / 2f));

            enemies.Add(new Enemy(new Vector2(ScreenWidth / 2f + 140f, ScreenHeight / 2f)));
            enemies.Add(new Enemy(new Vector2(ScreenWidth / 2f - 140f, ScreenHeight / 2f + 60f)));
            enemies.Add(new Enemy(new Vector2(ScreenWidth / 2f + 40f, ScreenHeight / 2f - 140f)));

            while (!Raylib.WindowShouldClose())
            {
                float deltaTime = Raylib.GetFrameTime();

                character.Update(deltaTime, mapa.Escenario, Vector2.Zero);

                foreach (var enemy in enemies)
                {
                    enemy.Update(deltaTime, character.Position, enemies, mapa.Escenario, Vector2.Zero);
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.SkyBlue);

                mapa.DibujarMapa(character, enemies);

                Raylib.EndDrawing();
            }
        }
        finally
        {
            foreach (var enemy in enemies)
            {
                enemy.Dispose();
            }
            enemies.Clear();

            Raylib.CloseWindow();
        }
    }
}