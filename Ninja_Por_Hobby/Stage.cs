using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace Ninja_Por_Hobby
{
    // Define el recorte visual de una casilla del suelo y si esa casilla bloquea al jugador.
    internal readonly record struct StageTile(Rectangle Source, bool HasCollision);

    // Guarda la imagen, posicion, capa de dibujo y colisiones independientes de un objeto del mapa.
    internal sealed class StageObject
    {
        // Las colisiones se expresan en pixeles relativos a la esquina superior izquierda del objeto.
        private readonly Rectangle[] collisionAreas;

        public string Name { get; }
        public Texture2D Texture { get; }
        public Rectangle Source { get; }
        public Rectangle Destination { get; }
        public bool HasCollision { get; set; }
        public bool DrawOverCharacter { get; }

        internal StageObject(string name, Texture2D texture, Rectangle source, Rectangle destination,
            bool hasCollision, Rectangle[] collisionAreas, bool drawOverCharacter)
        {
            Name = name;
            Texture = texture;
            Source = source;
            Destination = destination;
            HasCollision = hasCollision;
            this.collisionAreas = collisionAreas;
            DrawOverCharacter = drawOverCharacter;
        }

        // Convierte las colisiones locales a coordenadas del mapa.
        internal IEnumerable<Rectangle> GetCollisionAreas()
        {
            foreach (var area in collisionAreas)
            {
                yield return new Rectangle(
                    Destination.X + area.X,
                    Destination.Y + area.Y,
                    area.Width,
                    area.Height);
            }
        }
    }

    // Mantiene el suelo fijo, los objetos colocados manualmente y las consultas de colision del mapa.
    internal sealed class Stage : IDisposable
    {
        public const int TileSize = 16;

        // Cada rectangulo selecciona una variante de pasto en el tileset; la semilla del constructor
        // hace que el mismo mapa se genere igual en cada ejecucion.
        private static readonly Rectangle[] GrassVariants =
        {
            new(0, 192, TileSize, TileSize),
            new(0, 192, TileSize, TileSize),
            new(0, 192, TileSize, TileSize),
            new(16, 192, TileSize, TileSize),
            new(32, 192, TileSize, TileSize),
            new(64, 192, TileSize, TileSize)
        };

        // Cada atlas se carga una sola vez y se recupera mediante un identificador elegido desde Mapa.cs.
        private readonly Texture2D floor;
        private readonly Dictionary<string, Texture2D> tilesets = new(StringComparer.OrdinalIgnoreCase);

        // Matriz del suelo y lista ordenada de casas, arboles y otros objetos colocados a mano.
        private readonly StageTile[,] tiles;
        private readonly List<StageObject> objects = new();

        public int Columns { get; }
        public int Rows { get; }

        // Crea el mapa, registra los atlas disponibles y elige pasto con una semilla reproducible.
        public Stage(int columns, int rows, int seed = 2026)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);

            Columns = columns;
            Rows = rows;
            floor = Raylib.LoadTexture("Sprite_Sheets/Tilesets/TilesetFloor.png");
            RegisterTileset("House", "Sprite_Sheets/Tilesets/TilesetHouse.png");
            RegisterTileset("Nature", "Sprite_Sheets/Tilesets/TilesetNature.png");
            tiles = new StageTile[columns, rows];
            var random = new Random(seed);

            for (var y = 0; y < rows; y++)
            {
                for (var x = 0; x < columns; x++)
                {
                    var variant = GrassVariants[random.Next(GrassVariants.Length)];
                    tiles[x, y] = new StageTile(variant, HasCollision: false);
                }
            }
        }

        // Registra un atlas nuevo para que los objetos lo puedan seleccionar por id desde Mapa.cs.
        // Llama este metodo al crear el escenario; no registres dos veces el mismo id.
        public void RegisterTileset(string id, string texturePath)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("El tileset debe tener un identificador.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(texturePath))
            {
                throw new ArgumentException("La ruta del tileset no puede estar vacia.", nameof(texturePath));
            }

            if (tilesets.ContainsKey(id))
            {
                throw new ArgumentException($"Ya existe un tileset con el identificador '{id}'.", nameof(id));
            }

            var texture = Raylib.LoadTexture(texturePath);
            if (texture.Id == 0)
            {
                throw new InvalidOperationException($"No se pudo cargar el tileset '{id}' desde '{texturePath}'.");
            }

            tilesets.Add(id, texture);
        }

        // Agrega un objeto escogiendo el atlas por id, su recorte y su posicion/tamano en casillas.
        // Si collisionAreas es null, la colision cubre todo el objeto cuando hasCollision es true.
        // Si se proporciona una lista, cada rectangulo es local al objeto y deja libres las zonas omitidas.
        // Ejemplo: stage.AddObject("Casa", "House", new Rectangle(xAtlas, yAtlas, 64, 64), ...)
        // o stage.AddObject("Arbol", "Nature", new Rectangle(xAtlas, yAtlas, 32, 48), ...).
        // Para una casa con puerta, omite la zona de la puerta en los rectangulos de colision.
        public StageObject AddObject(string name, string tilesetId, Rectangle source,
            int column, int row, int widthInTiles, int heightInTiles, bool hasCollision,
            IReadOnlyList<Rectangle>? collisionAreas = null, bool drawOverCharacter = false)
        {
            var texture = GetTileset(tilesetId);

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("El objeto debe tener un nombre.", nameof(name));
            }

            if (source.Width <= 0 || source.Height <= 0 || source.X < 0 || source.Y < 0 ||
                source.X + source.Width > texture.Width || source.Y + source.Height > texture.Height)
            {
                throw new ArgumentOutOfRangeException(nameof(source), "El recorte debe estar dentro de la textura.");
            }

            if (widthInTiles <= 0 || heightInTiles <= 0 || column < 0 || row < 0 ||
                column + widthInTiles > Columns || row + heightInTiles > Rows)
            {
                throw new ArgumentOutOfRangeException(nameof(column), "El objeto debe caber dentro del mapa.");
            }

            var destination = new Rectangle(
                column * TileSize,
                row * TileSize,
                widthInTiles * TileSize,
                heightInTiles * TileSize);

            Rectangle[] objectCollisionAreas;
            if (collisionAreas is null)
            {
                objectCollisionAreas = new[] { new Rectangle(0, 0, destination.Width, destination.Height) };
            }
            else
            {
                objectCollisionAreas = new Rectangle[collisionAreas.Count];
                for (var i = 0; i < collisionAreas.Count; i++)
                {
                    var area = collisionAreas[i];
                    if (area.Width <= 0 || area.Height <= 0 || area.X < 0 || area.Y < 0 ||
                        area.X + area.Width > destination.Width || area.Y + area.Height > destination.Height)
                    {
                        throw new ArgumentOutOfRangeException(nameof(collisionAreas), "Cada colisión debe estar dentro del objeto.");
                    }

                    objectCollisionAreas[i] = area;
                }
            }

            var stageObject = new StageObject(name, texture, source, destination, hasCollision,
                objectCollisionAreas, drawOverCharacter);
            objects.Add(stageObject);
            return stageObject;
        }

        // Quita del mapa un objeto agregado previamente.
        public bool RemoveObject(StageObject stageObject) => objects.Remove(stageObject);

        // Dibuja el suelo y los objetos que van detras o al nivel del personaje.
        public void Draw(Vector2 origin)
        {
            for (var y = 0; y < Rows; y++)
            {
                for (var x = 0; x < Columns; x++)
                {
                    var position = new Vector2(origin.X + x * TileSize, origin.Y + y * TileSize);
                    Raylib.DrawTextureRec(floor, tiles[x, y].Source, position, Color.White);
                }
            }

            DrawObjects(origin, drawOverCharacter: false);
        }

        // Dibuja objetos marcados para pasar por delante del personaje, como ramas o partes del tejado.
        public void DrawForeground(Vector2 origin)
        {
            DrawObjects(origin, drawOverCharacter: true);
        }

        private void DrawObjects(Vector2 origin, bool drawOverCharacter)
        {
            foreach (var stageObject in objects)
            {
                if (stageObject.DrawOverCharacter != drawOverCharacter) continue;

                var destination = stageObject.Destination;
                destination.X += origin.X;
                destination.Y += origin.Y;
                Raylib.DrawTexturePro(stageObject.Texture, stageObject.Source, destination, Vector2.Zero, 0, Color.White);
            }
        }

        public StageTile GetTile(int column, int row)
        {
            ValidateCoordinates(column, row);
            return tiles[column, row];
        }

        public void SetTile(int column, int row, Rectangle source, bool hasCollision)
        {
            ValidateCoordinates(column, row);
            tiles[column, row] = new StageTile(source, hasCollision);
        }

        public bool HasCollision(int column, int row)
        {
            if (column < 0 || column >= Columns || row < 0 || row >= Rows)
            {
                return true;
            }

            return tiles[column, row].HasCollision;
        }

        // Devuelve true si el rectangulo del jugador sale del mapa o toca una casilla/objeto solido.
        public bool Collides(Rectangle bounds, Vector2 origin)
        {
            var mapBounds = new Rectangle(origin.X, origin.Y, Columns * TileSize, Rows * TileSize);
            if (bounds.X < mapBounds.X || bounds.Y < mapBounds.Y ||
                bounds.X + bounds.Width > mapBounds.X + mapBounds.Width ||
                bounds.Y + bounds.Height > mapBounds.Y + mapBounds.Height)
            {
                return true;
            }

            var firstColumn = Math.Max(0, (int)Math.Floor((bounds.X - origin.X) / TileSize));
            var firstRow = Math.Max(0, (int)Math.Floor((bounds.Y - origin.Y) / TileSize));
            var lastColumn = Math.Min(Columns - 1, (int)Math.Floor((bounds.X + bounds.Width - 0.001f - origin.X) / TileSize));
            var lastRow = Math.Min(Rows - 1, (int)Math.Floor((bounds.Y + bounds.Height - 0.001f - origin.Y) / TileSize));

            for (var row = firstRow; row <= lastRow; row++)
            {
                for (var column = firstColumn; column <= lastColumn; column++)
                {
                    if (tiles[column, row].HasCollision) return true;
                }
            }

            foreach (var stageObject in objects)
            {
                if (!stageObject.HasCollision) continue;

                foreach (var localBounds in stageObject.GetCollisionAreas())
                {
                    var worldBounds = localBounds;
                    worldBounds.X += origin.X;
                    worldBounds.Y += origin.Y;
                    if (Overlaps(worldBounds, bounds)) return true;
                }
            }

            return false;
        }

        // Libera las texturas al cerrar el escenario para no dejar recursos de GPU cargados.
        public void Dispose()
        {
            Raylib.UnloadTexture(floor);

            foreach (var texture in tilesets.Values)
            {
                Raylib.UnloadTexture(texture);
            }

            tilesets.Clear();
        }

        private Texture2D GetTileset(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Debes indicar el identificador del tileset.", nameof(id));
            }

            if (!tilesets.TryGetValue(id, out var texture))
            {
                throw new KeyNotFoundException($"No existe el tileset '{id}'. Registra el atlas con RegisterTileset antes de usarlo.");
            }

            return texture;
        }

        private static bool Overlaps(Rectangle first, Rectangle second)
        {
            return first.X < second.X + second.Width && first.X + first.Width > second.X &&
                   first.Y < second.Y + second.Height && first.Y + first.Height > second.Y;
        }

        private void ValidateCoordinates(int column, int row)
        {
            if (column < 0 || column >= Columns)
            {
                throw new ArgumentOutOfRangeException(nameof(column));
            }

            if (row < 0 || row >= Rows)
            {
                throw new ArgumentOutOfRangeException(nameof(row));
            }
        }
    }
    
}
