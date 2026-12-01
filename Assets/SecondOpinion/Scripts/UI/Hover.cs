// Second Opinion - pointer callbacks for term pills.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SecondOpinion
{
    /// <summary>Calls back on hover enter/exit and click, for term pills and tooltips.</summary>
    public class Hover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public Action onEnter, onExit, onClick;
        public void OnPointerEnter(PointerEventData e) { if (onEnter != null) onEnter(); }
        public void OnPointerExit(PointerEventData e) { if (onExit != null) onExit(); }
        public void OnPointerClick(PointerEventData e) { if (onClick != null) onClick(); }
    }
}
