using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    internal sealed class RosterSkin : IDisposable
    {
        private readonly Dictionary<(int, int, Color, Color, bool), Sprite> _surfaces = new();
        private Sprite _halo;
        private RenderTexture _backdrop;

        public Texture Backdrop(Texture source)
        {
            var shader = Resources.Load<Shader>("RosterBackdrop");
            if (shader == null || !shader.isSupported)
                return source;

            const int width = 480;
            int height = Mathf.RoundToInt((float)source.height * width / source.width);
            if (_backdrop == null || _backdrop.height != height)
            {
                if (_backdrop != null)
                    UnityEngine.Object.Destroy(_backdrop);
                _backdrop = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
                {
                    name = "Soft campaign backdrop",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
            }
            var material = new Material(shader);
            Graphics.Blit(source, _backdrop, material);
            UnityEngine.Object.Destroy(material);
            return _backdrop;
        }

        public void Paint(Image image, Color fill, Color edge, bool dashed = false)
        {
            var rect = image.rectTransform.rect;
            int width = Mathf.CeilToInt(rect.width);
            int height = Mathf.CeilToInt(rect.height);
            var key = (width, height, fill, edge, dashed);
            if (!_surfaces.TryGetValue(key, out var sprite))
            {
                int sampleWidth = Mathf.Min(width, 320);
                int sampleHeight = Mathf.Min(height, 320);
                var texture = new Texture2D(sampleWidth, sampleHeight, TextureFormat.RGBA32, false);
                var pixels = new Color32[sampleWidth * sampleHeight];
                float radius = Mathf.Min(11, height * .22f);
                float halfWidth = width * .5f;
                float halfHeight = height * .5f;
                float feather = Mathf.Max(1, Mathf.Max((float)width / sampleWidth, (float)height / sampleHeight));
                for (int y = 0; y < sampleHeight; y++)
                for (int x = 0; x < sampleWidth; x++)
                {
                    float u = (x + .5f) / sampleWidth;
                    float v = (y + .5f) / sampleHeight;
                    float px = Mathf.Abs(u * width - halfWidth);
                    float py = Mathf.Abs(v * height - halfHeight);
                    float dx = px - halfWidth + radius;
                    float dy = py - halfHeight + radius;
                    float distance = Mathf.Sqrt(Mathf.Max(0, dx) * Mathf.Max(0, dx) +
                                                Mathf.Max(0, dy) * Mathf.Max(0, dy))
                                     + Mathf.Min(0, Mathf.Max(dx, dy)) - radius;
                    float contour = Mathf.Clamp01(.5f + (1.1f + distance) / feather);
                    if (dashed && Mathf.Repeat(dx > dy ? v * height : u * width, 7) > 4)
                        contour = 0;
                    float light = .72f + .37f * v + .15f * (1 - u) * v;
                    Color body = new(fill.r * light, fill.g * light, fill.b * light, fill.a);
                    Color tint = Color.Lerp(body, edge, contour * edge.a);
                    tint.a = fill.a * Mathf.Clamp01(.5f - distance / feather);
                    pixels[y * sampleWidth + x] = tint;
                }
                sprite = Finish(texture, pixels, "Roster surface");
                _surfaces.Add(key, sprite);
            }
            image.sprite = sprite;
            image.color = Color.white;
        }

        public void Light(Image image, Color color, bool ring = false)
        {
            if (_halo == null)
            {
                const int size = 80;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float r = Vector2.Distance(new Vector2(x + .5f, y + .5f), Vector2.one * size / 2) / (size / 2);
                    float a = Mathf.Clamp01(1 - r);
                    pixels[y * size + x] = new Color(1, 1, 1, a * a);
                }
                _halo = Finish(texture, pixels, "Roster elemental halo");
            }
            image.sprite = _halo;
            image.color = color;
            if (ring)
                image.rectTransform.localScale = new Vector3(1, .18f, 1);
        }

        private static Sprite Finish(Texture2D texture, Color32[] pixels, string name)
        {
            texture.name = name;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
        }

        private static void Release(Sprite sprite)
        {
            UnityEngine.Object.Destroy(sprite.texture);
            UnityEngine.Object.Destroy(sprite);
        }

        public void Dispose()
        {
            foreach (var sprite in _surfaces.Values)
                Release(sprite);
            if (_halo != null)
                Release(_halo);
            if (_backdrop != null)
                UnityEngine.Object.Destroy(_backdrop);
        }
    }
}
