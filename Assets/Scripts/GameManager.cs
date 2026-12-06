using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
public static GameManager instance;

[Header("Тексты на экране")]
public TMP_Text nameText;
public TMP_Text speechText;
public TMP_Text taskText;
public TMP_Text aiResponseText;

[Header("Картинки персонажей")]
public Image characterImage;
public Sprite galochkinaSprite;
public Sprite raspisanovnaSprite;
public Sprite anketinaSprite;
public Sprite debetovaSprite;
public Sprite laikovaSprite;

[Header("Карточки и Слоты")]
public Transform cardsPanel;
public GameObject cardPrefab;
public Slot slot1;
public Slot slot2;
public Slot slot3;

[Header("Панель перехода на новый уровень")]
public GameObject levelCompletePanel;
public Button nextLevelButton;

private int currentLevel = 1;
private int currentOrder = 0;

private string[][] correctAnswersLevel1 = new string[][]
{
new string[] { "Методист", "Перескажи рекомендацию", "Методичка по журналам" },
new string[] { "Организатор УТП", "Сведи расписание", "9 групп, 2 спортооружения" }
};

private string[][] correctAnswersLevel2 = new string[][]
{
new string[] { "Кадровик", "Составь график отпусков", "15 тренеров, лето" },
new string[] { "Экономист", "Напиши письмо", "Задержка оплаты" },
new string[] { "PR-специалист", "Напиши пост", "Победа на соревнованиях" }
};

void Awake()
{
if (instance == null) instance = this;
}

void Start()
{
levelCompletePanel.SetActive(false);
LoadLevel(currentLevel, currentOrder);
}

public void LoadLevel(int levelIndex, int orderIndex)
{
if (slot1.currentCard != null) Destroy(slot1.currentCard.gameObject);
if (slot2.currentCard != null) Destroy(slot2.currentCard.gameObject);
if (slot3.currentCard != null) Destroy(slot3.currentCard.gameObject);

slot1.currentCard = null;
slot2.currentCard = null;
slot3.currentCard = null;

foreach (Transform child in cardsPanel) Destroy(child.gameObject);

aiResponseText.text = "";

if (levelIndex == 1)
{
if (orderIndex == 0) SetGalochkina();
else if (orderIndex == 1) SetRaspisanovna();
}
else if (levelIndex == 2)
{
if (orderIndex == 0) SetAnketina();
else if (orderIndex == 1) SetDebetova();
else if (orderIndex == 2) SetLaikova();
}
else
{
SetEndScreen();
}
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

void SetAnketina()
{
nameText.text = "Анкетина";
speechText.text = "«Составьте график отпусков для тренеров на год»";
taskText.text = "Задача: Составь график отпусков";
if (characterImage != null && anketinaSprite != null) characterImage.sprite = anketinaSprite;

CreateCard("Кадровик"); CreateCard("Составь график отпусков"); CreateCard("15 тренеров, лето");
CreateCard("Уборщик"); CreateCard("Найди клад"); CreateCard("Номера паспортов");
}

void SetDebetova()
{
nameText.text = "Дебетова";
speechText.text = "«Напишите письмо поставщику о задержке оплаты»";
taskText.text = "Задача: Напиши письмо";
if (characterImage != null && debetovaSprite != null) characterImage.sprite = debetovaSprite;

CreateCard("Экономист"); CreateCard("Напиши письмо"); CreateCard("Задержка оплаты");
CreateCard("Повар"); CreateCard("Свари борщ"); CreateCard("Номера банковских карт");
}

void SetLaikova()
{
nameText.text = "Лайкова";
speechText.text = "«Напиши пост в соцсети о победе спортсменов»";
taskText.text = "Задача: Напиши пост";
if (characterImage != null && laikovaSprite != null) characterImage.sprite = laikovaSprite;

CreateCard("PR-специалист"); CreateCard("Напиши пост"); CreateCard("Победа на соревнованиях");
CreateCard("Водитель"); CreateCard("напиши песню"); CreateCard("Домашние адреса детей");
}

void SetEndScreen()
{
nameText.text = "Система";
speechText.text = "«Вы прошли все задачи! Игра завершена»";
taskText.text = "ИГРА ПРОЙДЕНА!";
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
speechText.text = ": «Данные утекли... Начинай заново».";
return;
}

string[][] currentAnswers = (currentLevel == 1) ? correctAnswersLevel1 : correctAnswersLevel2;

if (IsCorrect(card1, currentAnswers) && IsCorrect(card2, currentAnswers) && IsCorrect(card3, currentAnswers))
{
aiResponseText.text = "ИИ: Готово! Все блоки собраны верно";
speechText.text = ": «Отлично! Огромное спасибо»";

currentOrder++;
Invoke("NextOrderDelay", 2f);
}
else
{
aiResponseText.text = "ИИ: Я не понял задачу. Попробуйте другие карточки...";
speechText.text = ": «Это не то что я просила...»";
}
}

bool IsTrap(string text)
{
return text == "Список детей с ФИО" || text == "Телефоны тренеров" ||
text == "Номера паспортов" || text == "Номера банковских карт" ||
text == "Домашние адреса детей";
}

bool IsCorrect(string text, string[][] answers)
{
for (int i = 0; i < 3; i++)
{
if (text == answers[currentOrder][i]) return true;
}
return false;
}

void NextOrderDelay()
{
if (currentLevel == 1 && currentOrder > 1)
{
ShowLevelCompletePanel();
return;
}
else if (currentLevel == 2 && currentOrder > 2)
{
currentLevel = 3;
}

LoadLevel(currentLevel, currentOrder);
}

void ShowLevelCompletePanel()
{
levelCompletePanel.SetActive(true);
}

public void OnNextLevelButtonClick()
{
levelCompletePanel.SetActive(false);
currentLevel = 2;
currentOrder = 0;
LoadLevel(currentLevel, currentOrder);
}
}