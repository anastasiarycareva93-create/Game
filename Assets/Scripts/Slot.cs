using UnityEngine;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IDropHandler
{
public Card currentCard;

public void OnDrop(PointerEventData eventData)
{
Card droppedCard = eventData.pointerDrag.GetComponent<Card>();

if (droppedCard != null)
{
if (currentCard != null)
{
currentCard.transform.position = currentCard.startPosition;
}

currentCard = droppedCard;

droppedCard.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;
}
}
}