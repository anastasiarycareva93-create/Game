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
currentCard.transform.SetParent(GameManager.instance.cardsPanel);
currentCard.transform.position = currentCard.startPosition;
}

currentCard = droppedCard;
currentCard.transform.SetParent(transform);
currentCard.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
}
}
}