using UnityEngine;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IDropHandler
{
public Card currentCard;
public Transform canvasTransform;

void Start()
{
if (canvasTransform == null)
{
canvasTransform = GetComponentInParent<Canvas>().transform;
}
}

public void OnDrop(PointerEventData eventData)
{
Card droppedCard = eventData.pointerDrag.GetComponent<Card>();

if (droppedCard != null)
{
if (currentCard != null)
{
currentCard.transform.SetParent(currentCard.homePanel);
currentCard.transform.position = currentCard.startPosition;
}

currentCard = droppedCard;

droppedCard.transform.SetParent(canvasTransform);
droppedCard.transform.position = transform.position;
}
}
}