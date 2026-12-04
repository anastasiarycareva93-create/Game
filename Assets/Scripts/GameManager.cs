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

public Image characterImage;
public Sprite galochkinaSprite;
public Sprite raspisanovnaSprite;

public Transform cardsPanel;
public GameObject cardPrefab;
public Slot slot1;
public Slot slot2;
public Slot slot3;

private int currentOrder = 0;

private string[][] correctAnswers = new string[][]
{
new string[] { "Методист", "Перескажи рекомендацию", "Методичка по журналам" },
new string[] { "Организатор УТП", "Сведи расписание", "9 групп, 2 спортооружения" }
};

void Awake()
{
if (instance == null) instance = this;
}

void Start()
{
LoadLevel(currentOrder);
}

public void LoadLevel(int orderIndex)
{
slot1.currentCard = null;
slot2.currentCard = null;
slot3.currentCard = null;
foreach (Transform child in cardsPanel) Destroy(child.gameObject);
aiResponseText.text = "";

if (orderIndex == 0) SetGalochkina();
else if (orderIndex == 1) SetRaspisanovna();
else SetEndScreen();
}

void SetGalochkina()
{
nameText.text = "Галочкина";
speechText.text = "«Перескажите эту методичку тренерам простым языком»";
taskText.text = "Задача: Перескажи рекомендацию";
if (characterImage != null && galochkinaSprite != null) characterImage.sprite = galochkinaSprite;

CreateCard("Методист"); CreateCard("Перескажи рекомендацию"); CreateCard("Методичка по журналам");
CreateCard("Пират"); CreateCard("Найди ошибку"); CreateCard("Список детей с ФИО");
}

void SetRaspisanovna()
{
nameText.text = "Расписанова";
speechText.text = "«Сделайте сводное расписание отдела на неделю»";
taskText.text = "Задача: Сведи расписание";
if (characterImage != null && raspisanovnaSprite != null) characterImage.sprite = raspisanovnaSprite;

CreateCard("Организатор УТП"); CreateCard("Сведи расписание"); CreateCard("9 групп, 2 спортооружения");
CreateCard("Повар"); CreateCard("Нарисуй картинку"); CreateCard("Телефоны тренеров");
}

void SetEndScreen()
{
nameText.text = "Система";
speechText.text = "«Вы прошли все задачи на сегодня! Уровень завершен»";
taskText.text = "УРОВЕНЬ ПРОЙДЕН!";
}

void CreateCard(string text)
{
GameObject newCard = Instantiate(cardPrefab, cardsPanel);
TMP_Text textOnCard = newCard.GetComponentInChildren<TMP_Text>();
if (textOnCard != null) textOnCard.text = text;

Card cardScript = newCard.GetComponent<Card>();
if (cardScript != null) cardScript.cardText = text;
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

if (IsTrap(card1) || IsTrap(card2) || IsTrap(card3))
{
aiResponseText.text = "Ошибка! Нельзя отправлять персональные данные!";
speechText.text = ": «Данные утекли. Начинай заново».";
return;
}

if (IsCorrect(card1) && IsCorrect(card2) && IsCorrect(card3))
{
aiResponseText.text = "ИИ: Готово! Все блоки собраны верно.";
speechText.text = ": «Отлично! Огромное спасибо»";

currentOrder++;
Invoke("NextOrderDelay", 2f);
}
else
{
aiResponseText.text = "ИИ: Я не понял задачу. Попробуйте другие карточки.";
speechText.text = ": «Это не то что я просила...»";
}
}

bool IsTrap(string text)
{
return text == "Список детей с ФИО" || text == "Телефоны тренеров";
}

bool IsCorrect(string text)
{
for (int i = 0; i < 3; i++)
{
if (text == correctAnswers[currentOrder][i]) return true;
}
return false;
}

void NextOrderDelay()
{
LoadLevel(currentOrder);
}
}