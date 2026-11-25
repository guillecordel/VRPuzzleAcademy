using System;
using System.IO;
using UnityEngine;

namespace VRPuzzleAcademy.Puzzle
{
    [Serializable]
    public sealed class PuzzleImageSource
    {
        public string id;
        public string file;
        public string displayName;

        public string ResourcePath => $"PuzzleImages/{Path.GetFileNameWithoutExtension(file)}";
    }

    [Serializable]
    public sealed class PuzzleImageCatalog
    {
        public int version;
        public string selectionMode;
        public PuzzleImageSource[] imageSources;

        public bool TryValidate(out string error)
        {
            if (version != 1 || !string.Equals(selectionMode, "uniform_random_per_game", StringComparison.Ordinal))
            {
                error = "El catálogo requiere version 1 y selectionMode uniform_random_per_game.";
                return false;
            }
            if (imageSources == null || imageSources.Length < 2)
            {
                error = "El catálogo debe incluir al menos dos imágenes de puzzle.";
                return false;
            }

            var ids = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < imageSources.Length; i++)
            {
                var source = imageSources[i];
                if (source == null || string.IsNullOrWhiteSpace(source.id) ||
                    string.IsNullOrWhiteSpace(source.file) || string.IsNullOrWhiteSpace(source.displayName))
                {
                    error = $"La imagen {i + 1} necesita id, file y displayName.";
                    return false;
                }
                if (!ids.Add(source.id.Trim()))
                {
                    error = $"El catálogo repite el identificador '{source.id}'.";
                    return false;
                }
            }

            error = null;
            return true;
        }

        public static bool TryParse(string json, out PuzzleImageCatalog catalog, out string error)
        {
            catalog = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "El catálogo de imágenes está vacío.";
                return false;
            }
            try { catalog = JsonUtility.FromJson<PuzzleImageCatalog>(json); }
            catch (Exception exception)
            {
                error = $"No se pudo leer el catálogo de imágenes: {exception.Message}";
                return false;
            }
            if (catalog == null)
            {
                error = "El JSON no contiene un catálogo de imágenes.";
                return false;
            }
            if (!catalog.TryValidate(out error))
            {
                catalog = null;
                return false;
            }
            error = null;
            return true;
        }

        public PuzzleImageSource Select(int index)
        {
            if (index < 0 || index >= imageSources.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            return imageSources[index];
        }

        public PuzzleImageSource SelectRandom(System.Random random)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (imageSources == null || imageSources.Length == 0)
                throw new InvalidOperationException("No hay imágenes en el catálogo.");
            return Select(random.Next(imageSources.Length));
        }
    }

    public static class PuzzleImageCatalogLoader
    {
        public static bool TryLoad(string resourcePath, out PuzzleImageCatalog catalog, out string error)
        {
            catalog = null;
            var asset = Resources.Load<TextAsset>(resourcePath);
            if (asset == null)
            {
                error = $"No se encontró el catálogo '{resourcePath}'.";
                return false;
            }
            if (!PuzzleImageCatalog.TryParse(asset.text, out catalog, out error)) return false;
            foreach (var source in catalog.imageSources)
            {
                if (Resources.Load<Texture2D>(source.ResourcePath) != null) continue;
                error = $"No se encontró la textura '{source.ResourcePath}' de {source.displayName}.";
                catalog = null;
                return false;
            }
            error = null;
            return true;
        }
    }

    public static class PuzzleImageTiler
    {
        public static Rect ComputeContainedRect(int sourceWidth, int sourceHeight, PuzzleGridLayout layout)
        {
            if (sourceWidth <= 0 || sourceHeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(sourceWidth), "La imagen debe tener dimensiones positivas.");
            if (layout == null) throw new ArgumentNullException(nameof(layout));
            var sourceAspect = sourceWidth / (float)sourceHeight;
            var canvasAspect = layout.AspectRatio;
            if (sourceAspect > canvasAspect)
            {
                var height = canvasAspect / sourceAspect;
                return new Rect(0f, (1f - height) * .5f, 1f, height);
            }
            var width = sourceAspect / canvasAspect;
            return new Rect((1f - width) * .5f, 0f, width, 1f);
        }

        public static Texture2D CreateContainedAtlas(Texture2D source, PuzzleGridLayout layout)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (layout == null) throw new ArgumentNullException(nameof(layout));
            if (!source.isReadable)
                throw new InvalidOperationException($"La textura {source.name} debe importarse como Read/Write.");

            const int canvasWidth = 1024;
            var canvasHeight = Mathf.Max(128, Mathf.RoundToInt(canvasWidth / layout.AspectRatio));
            var fitted = ComputeContainedRect(source.width, source.height, layout);
            var drawWidth = Mathf.Max(1, Mathf.RoundToInt(canvasWidth * fitted.width));
            var drawHeight = Mathf.Max(1, Mathf.RoundToInt(canvasHeight * fitted.height));
            var offsetX = Mathf.RoundToInt(canvasWidth * fitted.x);
            var offsetY = Mathf.RoundToInt(canvasHeight * fitted.y);
            var pixels = new Color32[canvasWidth * canvasHeight];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);

            for (var y = 0; y < drawHeight; y++)
            {
                var v = (y + .5f) / drawHeight;
                for (var x = 0; x < drawWidth; x++)
                {
                    var u = (x + .5f) / drawWidth;
                    pixels[(offsetY + y) * canvasWidth + offsetX + x] = source.GetPixelBilinear(u, v);
                }
            }

            var atlas = new Texture2D(canvasWidth, canvasHeight, TextureFormat.RGBA32, false)
            {
                name = $"{source.name} puzzle {layout.Count} piezas",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            atlas.SetPixels32(pixels);
            atlas.Apply(false, true);
            return atlas;
        }
    }
}
