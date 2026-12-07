using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Raylib_cs;

namespace Ninja_Por_Hobby
{
    // Es el punto central donde se define el mapa y se dibuja junto con el personaje y los enemigos.
    internal sealed class Mapa : IDisposable
    {
        private const int TileSize = Stage.TileSize;
        private readonly Stage stage;
        private readonly Vector2 origin = Vector2.Zero;

        // El personaje y los enemigos usan este mismo Stage para consultar colisiones durante el movimiento.
        public Stage Escenario => stage;

        // Carga el escenario una sola vez y coloca aquí todos los objetos fijos del mapa.
        public Mapa(int screenWidth, int screenHeight)
        {
            var columns = (screenWidth + TileSize - 1) / TileSize;
            var rows = (screenHeight + TileSize - 1) / TileSize;
            stage = new Stage(columns, rows);
            CrearObjetos();
        }

        // Define casas y árboles con colisión mediante stage.AddObject.
        private void CrearObjetos()
        {
            #region Pueblo
            stage.AddObject(
                "Casa",
                "House",
                new Rectangle(0, 0, 64, 48),
                20, 15,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(16, 16, 100, 64), // pared superior
                    new Rectangle(0, 32, 32, 64),   // pared izquierda
                    new Rectangle(64, 32, 64, 64)   // pared derecha
                });

            stage.AddObject(
                "Casa2",
                "House",
                new Rectangle(0, 0, 64, 48),
                32, 14,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(16, 16, 100, 64),
                    new Rectangle(0, 32, 32, 64),
                    new Rectangle(64, 32, 64, 64)
                });

            stage.AddObject(
                "Casa3",
                "House",
                new Rectangle(0, 0, 64, 48),
                12, 32,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(16, 16, 100, 64),
                    new Rectangle(0, 32, 32, 64),
                    new Rectangle(64, 32, 64, 64)
                });

            stage.AddObject(
                "Casa4",
                "House",
                new Rectangle(0, 0, 64, 48),
                28, 30,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(16, 16, 100, 64),
                    new Rectangle(0, 32, 32, 64),
                    new Rectangle(64, 32, 64, 64)
                });
            #endregion

            #region Naturaleza
            stage.AddObject(
                "Arboles1",
                "Nature",
                new Rectangle(0, 80, 64, 48),
                6, 2,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles2",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                3, 8,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 0, 112, 96),
                });
            stage.AddObject(
                "Arboles3",
                "Nature",
                new Rectangle(64, 32, 64, 48),
                0, 13,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles4",
                "Nature",
                new Rectangle(64, 32, 64, 48),
                2, 18,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles5",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                0, 23,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles6",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                3, 28,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles7",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                1, 33,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles8",
                "Nature",
                new Rectangle(0, 80, 64, 48),
                0, 38,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles9",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                2, 43,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles10",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                5, 48,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles11",
                "Nature",
                new Rectangle(64, 32, 64, 48),
                14, 0,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles12",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                0, 0,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles13",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                21, 3,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles14",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                29, 0,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles15",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                36, 2,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles16",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                12, 22,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles17",
                "Nature",
                new Rectangle(64, 32, 64, 48),
                22, 24,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles18",
                "Nature",
                new Rectangle(0, 80, 64, 48),
                40, 10,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles19",
                "Nature",
                new Rectangle(64, 32, 64, 48),
                42, 22,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            stage.AddObject(
                "Arboles20",
                "Nature",
                new Rectangle(0, 32, 64, 48),
                40, 36,
                8, 6,
                hasCollision: true,
                collisionAreas: new[]
                {
                    new Rectangle(6, 32, 112, 64),
                });
            #endregion
        }

        // Dibuja el mapa completo e intercala al personaje y a los enemigos entre fondo y primer plano.
        public void DibujarMapa(Character? character = null, IEnumerable<Enemy>? enemies = null)
        {
            stage.Draw(origin);

            if (enemies is not null)
            {
                foreach (var enemy in enemies.OrderBy(e => e.Position.Y))
                {
                    enemy.Draw();
                }
            }

            character?.Draw();
            stage.DrawForeground(origin);
        }

        // Libera las texturas que pertenecen al escenario al cerrar el juego.
        public void Dispose()
        {
            stage.Dispose();
        }
    }
}