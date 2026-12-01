// Second Opinion - wrapping row layout for chips and pills.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SecondOpinion
{
    /// <summary>Lays children out left to right and wraps to new rows (for chips and pills).</summary>
    public class FlowLayoutGroup : LayoutGroup
    {
        public float spacingX = 8, spacingY = 8;
        float totalH;

        float ChildW(RectTransform c) { return Mathf.Min(LayoutUtility.GetPreferredWidth(c), Mathf.Max(10f, rectTransform.rect.width - padding.horizontal)); }

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            float w = padding.horizontal;
            foreach (RectTransform c in rectChildren) w = Mathf.Max(w, LayoutUtility.GetMinWidth(c) + padding.horizontal);
            SetLayoutInputForAxis(w, w, -1, 0);
        }
        public override void CalculateLayoutInputVertical()
        {
            totalH = Run(false);
            SetLayoutInputForAxis(totalH, totalH, -1, 1);
        }
        public override void SetLayoutHorizontal() { Run(true); }
        public override void SetLayoutVertical() { Run(true); }

        float Run(bool apply)
        {
            float maxW = rectTransform.rect.width - padding.horizontal;
            float x = 0, y = 0, rowH = 0;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform c = rectChildren[i];
                float w = ChildW(c), h = LayoutUtility.GetPreferredHeight(c);
                if (x > 0 && x + w > maxW) { x = 0; y += rowH + spacingY; rowH = 0; }
                if (apply)
                {
                    SetChildAlongAxis(c, 0, padding.left + x, w);
                    SetChildAlongAxis(c, 1, padding.top + y, h);
                }
                x += w + spacingX; rowH = Mathf.Max(rowH, h);
            }
            return padding.vertical + y + rowH;
        }
    }
}
