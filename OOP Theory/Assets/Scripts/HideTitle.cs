using UnityEngine;
using UnityEngine.EventSystems;

public class HideTitle : MonoBehaviour, IPointerDownHandler
{

    public void OnPointerDown(PointerEventData eventData)
    { 
        Destroy(eventData.pointerCurrentRaycast.gameObject.GetComponentInParent<Canvas>().gameObject);
    }
}
