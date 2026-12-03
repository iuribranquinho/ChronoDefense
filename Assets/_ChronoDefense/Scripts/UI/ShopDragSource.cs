// Arrastar um cartão da loja (torre ou herói) até o mapa, como no BTD6: a prévia segue o dedo e soltar no chão
// livre constrói. Soltar de volta sobre a loja cancela. Tocar e soltar sem arrastar continua sendo o clique do cartão
// (modo toque-toque). Zero-GC: só repassa a posição do PointerEventData.
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ChronoDefense.UI
{
    public sealed class ShopDragSource : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public TowerPlacer Placer;
        /// <summary>Entra no modo de posicionamento deste cartão (sem alternar/cancelar).</summary>
        public Action Begin;
        bool _dragging;

        public void OnBeginDrag(PointerEventData e)
        {
            _dragging = false;
            if (Placer == null) return;
            Begin?.Invoke();
            _dragging = Placer.IsPlacing;
            if (_dragging) Placer.DragPreview(e.position, OverUi(e));
        }

        public void OnDrag(PointerEventData e)
        {
            if (_dragging) Placer.DragPreview(e.position, OverUi(e));
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!_dragging) return;
            _dragging = false;
            Placer.DropAt(e.position, OverUi(e));
        }

        static bool OverUi(PointerEventData e) => e.pointerCurrentRaycast.gameObject != null;
    }
}
