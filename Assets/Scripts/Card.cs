using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
public string cardText;
public Vector3 startPosition;

public Transform homePanel;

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

if (homePanel != null && transform.parent != homePanel)
{
transform.SetParent(homePanel);
}

transform.SetAsLastSibling();
}

public void OnDrag(PointerEventData eventData)
{
transform.position = eventData.position;
}

public void OnEndDrag(PointerEventData eventData)
{
canvasGroup.blocksRaycasts = true;

Slot[] slots = FindObjectsByType<Slot>(FindObjectsSortMode.None);
bool foundSlot = false;

foreach (Slot slot in slots)
{
if (Vector3.Distance(transform.position, slot.transform.position) < 100f)
{
foundSlot = true;
break;
}
}

if (!foundSlot)
{
transform.SetParent(homePanel);
transform.localPosition = startPosition;

if (homePanel.GetComponent<HorizontalLayoutGroup>() != null)
{
homePanel.GetComponent<HorizontalLayoutGroup>().SetLayoutHorizontal();
}
}
}
}