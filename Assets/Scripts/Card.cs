using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
public string cardText;
public Vector3 startPosition;

private CanvasGroup canvasGroup;
private RectTransform rectTransform;
private Canvas canvas;

private RectTransform cardRect;

void Start()
{
canvasGroup = GetComponent<CanvasGroup>();
if (canvasGroup == null)
{
canvasGroup = gameObject.AddComponent<CanvasGroup>();
}

rectTransform = GetComponent<RectTransform>();
canvas = GetComponentInParent<Canvas>();
startPosition = transform.position;
cardRect = transform.parent.GetComponent<RectTransform>();
}

public void OnBeginDrag(PointerEventData eventData)
{
canvasGroup.blocksRaycasts = false;
startPosition = transform.position;
transform.SetAsLastSibling();
}

public void OnDrag(PointerEventData eventData)
{
Vector2 localPoint;

float scaleFactor = canvas.scaleFactor;

RectTransformUtility.ScreenPointToLocalPointInRectangle(
cardRect,
eventData.position,
canvas.worldCamera,
out localPoint);

rectTransform.localPosition = localPoint;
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