using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    // Separate line geometry keeps the border opaque while the panel stays translucent.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CampaignPanelBorder : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var rect = rectTransform.rect;
            Ring(vh, rect, 14, 2.25f, color);
            Ring(vh, Inset(rect, 6), 8, 1, new Color(color.r, color.g, color.b, .45f));
        }

        private static Rect Inset(Rect rect, float inset) =>
            new(rect.x + inset, rect.y + inset, Mathf.Max(0, rect.width - inset * 2), Mathf.Max(0, rect.height - inset * 2));

        private static void Ring(VertexHelper vh, Rect rect, float radius, float width, Color tint)
        {
            if (rect.width <= width * 2 || rect.height <= width * 2) return;
            radius = Mathf.Min(radius, Mathf.Min(rect.width, rect.height) * .5f);
            var inner = Inset(rect, width);
            int start = vh.currentVertCount;
            for (int corner = 0; corner < 4; corner++)
            for (int step = 0; step <= 8; step++)
            {
                float angle = (corner * 90 + step * 90f / 8) * Mathf.Deg2Rad;
                Vector2 direction = new(Mathf.Cos(angle), Mathf.Sin(angle));
                vh.AddVert(Center(rect, radius, corner) + direction * radius, tint, Vector2.zero);
                float innerRadius = Mathf.Max(0, radius - width);
                vh.AddVert(Center(inner, innerRadius, corner) + direction * innerRadius, tint, Vector2.zero);
            }
            for (int i = 0; i < 36; i++)
            {
                int a = start + i * 2, b = start + ((i + 1) % 36) * 2;
                vh.AddTriangle(a, b, a + 1);
                vh.AddTriangle(a + 1, b, b + 1);
            }
        }

        private static Vector2 Center(Rect rect, float radius, int corner) =>
            new(corner == 0 || corner == 3 ? rect.xMax - radius : rect.xMin + radius,
                corner < 2 ? rect.yMax - radius : rect.yMin + radius);
    }
}
