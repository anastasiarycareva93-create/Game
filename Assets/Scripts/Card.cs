using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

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
}

public void OnBeginDrag(PointerEventData eventData)
{
canvasGroup.blocksRaycasts = false;
startPosition = transform.position;
}

public void OnDrag(PointerEventData eventData)
{
transform.position = eventData.position;
}

public void OnEndDrag(PointerEventData eventData)
{
canvasGroup.blocksRaycasts = true;
if (transform.parent.GetComponent<HorizontalLayoutGroup>() != null)
{
transform.position = startPosition;

transform.parent.GetComponent<HorizontalLayoutGroup>().SetLayoutHorizontal();
}
}
}