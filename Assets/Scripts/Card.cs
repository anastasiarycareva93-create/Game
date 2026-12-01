using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
public string cardText;
public Vector3 startPosition;

private CanvasGroup canvasGroup;

void Start()
{
canvasGroup = GetComponent<CanvasGroup>();
if (canvasGroup == null)
{
canvasGroup = gameObject.AddComponent<CanvasGroup>();
}
startPosition = transform.position;
}

public void OnBeginDrag(PointerEventData eventData)
{
canvasGroup.blocksRaycasts = false;
startPosition = transform.position;
}

public void OnDrag(PointerEventData eventData)
{
Vector3 mousePos = Mouse.current.position.ReadValue();
transform.position = mousePos;
}

public void OnEndDrag(PointerEventData eventData)
{
canvasGroup.blocksRaycasts = true;

if (transform.position != startPosition)
{
transform.position = startPosition;
}
}
}