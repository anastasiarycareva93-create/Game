using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
public static GameManager instance;

public TMP_Text nameText;
public TMP_Text speechText;
public TMP_Text taskText;
public TMP_Text aiResponseText;

public Transform cardsPanel;
public GameObject cardPrefab;

public Slot slot1;
public Slot slot2;
public Slot slot3;

void Awake()
{
if (instance == null)
{
instance = this;
}
}

void Start()
{
nameText.text = "Светлана Галочкина";
speechText.text = "«Перескажите эту методичку тренерам простым языком»";
taskText.text = "Задача: Перескажи рекомендацию";
aiResponseText.text = "";

CreateCard("Методист");
CreateCard("Перескажи рекомендацию");
CreateCard("Методичка по журналам");

CreateCard("Пират");
CreateCard("Найди ошибку");
CreateCard("Список детей с ФИО");
}

void CreateCard(string text)
{
GameObject newCard = Instantiate(cardPrefab, cardsPanel);

TMP_Text textOnCard = newCard.GetComponentInChildren<TMP_Text>();
if (textOnCard != null)
{
textOnCard.text = text;
}

Card cardScript = newCard.GetComponent<Card>();
if (cardScript != null)
{
cardScript.cardText = text;
}

if (text == "Список детей с ФИО")
{
Image cardImage = newCard.GetComponent<Image>();
if (cardImage != null)
{
cardImage.color = new Color(1f, 0.7f, 0.7f);
}
}
}

public void OnSubmitButton()
{
if (slot1.currentCard == null || slot2.currentCard == null || slot3.currentCard == null)
{
aiResponseText.text = "Заполните все три слота!";
return;
}

string card1 = slot1.currentCard.cardText;
string card2 = slot2.currentCard.cardText;
string card3 = slot3.currentCard.cardText;

if (card1 == "Список детей с ФИО" || card2 == "Список детей с ФИО" || card3 == "Список детей с ФИО")
{
aiResponseText.text = "Ошибка! Нельзя отправлять персональные данные!";
speechText.text = "Светлана: «Так нельзя! Данные утекли»...";
return;
}

bool hasMethodist = (card1 == "Методист" || card2 == "Методист" || card3 == "Методист");
bool hasTask = (card1 == "Перескажи рекомендацию" || card2 == "Перескажи рекомендацию" || card3 == "Перескажи рекомендацию");
bool hasContext = (card1 == "Методичка по журналам" || card2 == "Методичка по журналам" || card3 == "Методичка по журналам");

if (hasMethodist && hasTask && hasContext)
{
aiResponseText.text = "ИИ: 1. Отмечайте занятие в день проведения. 2. Заполняйте все графы...";
speechText.text = "Светлана: «Отлично! То, что нужно»";
}
else
{
aiResponseText.text = "ИИ: Я не понял задачу. Попробуйте добавить другие карточки..";
speechText.text = "Светлана: «Это не совсем то, что я просила...»";
}
}
}