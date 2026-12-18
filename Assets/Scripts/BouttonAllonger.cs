using UnityEngine;
using UnityEngine.EventSystems;

public class BoutonAllonger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private CableSpawn cable;

    public void OnPointerDown(PointerEventData e) { cable.SetAllonge(true); }
    public void OnPointerUp(PointerEventData e) { cable.SetAllonge(false); }
    public void OnPointerExit(PointerEventData e) { cable.SetAllonge(false); } // le doigt glisse hors du bouton
}