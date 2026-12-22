using System.Collections;
using System.Collections.Generic;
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
public Sprite anketinaSprite;
public Sprite debetovaSprite;
public Sprite laikovaSprite;
public Sprite spravkinSprite;
public Sprite vydohovaSprite;
public Sprite stateikinSprite;
public Sprite zachetovSprite;
public Sprite finishevaSprite;
public Sprite porogovSprite;

public Transform cardsPanel;
public GameObject cardPrefab;
public Slot slot1;
public Slot slot2;
public Slot slot3;

public GameObject levelCompletePanel;

private int currentLevel = 1;
private int currentOrder = 0;
private List<string> currentCardsToSpawn = new List<string>();

private string[][] answersLevel1 = new string[][]
{
new string[] { "Методист", "Перескажи рекомендацию", "Методичка по журналам" },
new string[] { "Организатор УТП", "Сведи расписание", "9 групп, 2 спортооружения" }
};

private string[][] answersLevel2 = new string[][]
{
new string[] { "Кадровик", "Составь график отпусков", "15 тренеров, лето" },
new string[] { "Экономист", "Напиши письмо", "Задержка оплаты" },
new string[] { "PR-специалист", "Напиши пост", "Победа на соревнованиях" }
};

private string[][] answersLevel3 = new string[][]
{
new string[] { "Врач", "Напиши памятку", "Соревнования по плаванию" },
new string[] { "Психолог", "Напиши текст беседы", "Группа 14-16 лет" }
};

private string[][] answersLevel4 = new string[][]
{
new string[] { "Юрисконсульт", "Составь проект договора", "Поставка питания" },
new string[] { "Специалист по спортподготовке", "Сравни с нормативами", "Результаты КПН" }
};

private string[][] answersLevel5 = new string[][]
{
new string[] { "Консультант по ИИ", "Предложи 3 проекта", "Задачи: журналы, меддопуски" },
new string[] { "Тренер по гребле", "Составь план тренировок", "Группа 12-14 лет" },
new string[] { "Спичрайтер", "Напиши приветствие на 2 мин", "Первенство, 120 участников" }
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
currentCardsToSpawn.Clear();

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
else if (levelIndex == 3)
{
if (orderIndex == 0) SetSpravkin();
else if (orderIndex == 1) SetVydohova();
}
else if (levelIndex == 4)
{
if (orderIndex == 0) SetStateikin();
else if (orderIndex == 1) SetZachetov();
}
else if (levelIndex == 5)
{
if (orderIndex == 0) SetFinisheva1();
else if (orderIndex == 1) SetPorogov();
else if (orderIndex == 2) SetFinisheva2();
}
else
{
SetEndScreen();
}

SpawnShuffledCards();
}

void SetGalochkina()
{
nameText.text = "Галочкина";
StartCoroutine(TypeText(speechText, "«Перескажите эту методичку тренерам простым языком, а то они у меня ничего не понимают...»"));
taskText.text = "Задача: Перескажи рекомендацию";
if (characterImage != null && galochkinaSprite != null) characterImage.sprite = galochkinaSprite;
CreateCard("Методист"); CreateCard("Перескажи рекомендацию"); CreateCard("Методичка по журналам");
CreateCard("Пират"); CreateCard("Найди ошибку"); CreateCard("Список детей с ФИО");
}

void SetRaspisanovna()
{
nameText.text = "Расписанова";
StartCoroutine(TypeText(speechText, "«Сделайте сводное расписание отдела на неделю! У меня уже голова кругом от этих графиков...»"));
taskText.text = "Задача: Сведи расписание";
if (characterImage != null && raspisanovnaSprite != null) characterImage.sprite = raspisanovnaSprite;
CreateCard("Организатор УТП"); CreateCard("Сведи расписание"); CreateCard("9 групп, 2 спортооружения");
CreateCard("Повар"); CreateCard("Нарисуй картинку"); CreateCard("Телефоны тренеров");
}

void SetAnketina()
{
nameText.text = "Анкетина";
StartCoroutine(TypeText(speechText, "«Ой, составьте график отпусков для тренеров на год... Начальство требует срочно!»"));
taskText.text = "Задача: Составь график отпусков";
if (characterImage != null && anketinaSprite != null) characterImage.sprite = anketinaSprite;
CreateCard("Кадровик"); CreateCard("Составь график отпусков"); CreateCard("15 тренеров, лето");
CreateCard("Уборщик"); CreateCard("Найди клад"); CreateCard("Номера паспортов");
}

void SetDebetova()
{
nameText.text = "Дебетова";
StartCoroutine(TypeText(speechText, "«Напишите письмо поставщику о задержке оплаты. Только вежливо, а то мы с ними поссоримся!»"));
taskText.text = "Задача: Напиши письмо";
if (characterImage != null && debetovaSprite != null) characterImage.sprite = debetovaSprite;
CreateCard("Экономист"); CreateCard("Напиши письмо"); CreateCard("Задержка оплаты");
CreateCard("Повар"); CreateCard("требуй агрессивнее"); CreateCard("Номера банковских карт");
}

void SetLaikova()
{
nameText.text = "Лайкова";
StartCoroutine(TypeText(speechText, "«Срочно нужен пост в соцсети о победе наших спортсменов! Давай, зажигай!»"));
taskText.text = "Задача: Напиши пост";
if (characterImage != null && laikovaSprite != null) characterImage.sprite = laikovaSprite;
CreateCard("PR-специалист"); CreateCard("Напиши пост"); CreateCard("Победа на соревнованиях");
CreateCard("Водитель"); CreateCard("Спой песню"); CreateCard("Домашние адреса детей");
}

void SetSpravkin()
{
nameText.text = "Справкин";
StartCoroutine(TypeText(speechText, "«Напишите памятку: какие справки нужны для допуска на соревнования. Очень важно!»"));
taskText.text = "Задача: Напиши памятку";
if (characterImage != null && spravkinSprite != null) characterImage.sprite = spravkinSprite;
CreateCard("Врач"); CreateCard("Напиши памятку"); CreateCard("Соревнования по плаванию");
CreateCard("напиши красиво"); CreateCard("в стихах"); CreateCard("Диагнозы детей");
}

void SetVydohova()
{
nameText.text = "Выдохова";
StartCoroutine(TypeText(speechText, "«Подготовь текст беседы перед важным стартом для группы 14-16 лет... Они так волнуются!»"));
taskText.text = "Задача: Напиши текст беседы";
if (characterImage != null && vydohovaSprite != null) characterImage.sprite = vydohovaSprite;
CreateCard("Психолог"); CreateCard("Напиши текст беседы"); CreateCard("Группа 14-16 лет");
CreateCard("добавь цитату"); CreateCard("напиши подробнее"); CreateCard("Результаты психотестов");
}

void SetStateikin()
{
nameText.text = "Статейкин";
StartCoroutine(TypeText(speechText, "«Подготовь проект договора с поставщиком питания. Только без ошибок, а то потом замучаемся!»"));
taskText.text = "Задача: Составь проект договора";
if (characterImage != null && stateikinSprite != null) characterImage.sprite = stateikinSprite;
CreateCard("Юрисконсульт"); CreateCard("Составь проект договора"); CreateCard("Поставка питания");
CreateCard("покажи только лучших"); CreateCard("сравни результаты"); CreateCard("Паспортные данные");
}

void SetZachetov()
{
nameText.text = "Зачетов";
StartCoroutine(TypeText(speechText, "«Сведите результаты КПН и покажите невыполнивших. Ну, кто там у нас отличился?..»"));
taskText.text = "Задача: Сравни с нормативами";
if (characterImage != null && zachetovSprite != null) characterImage.sprite = zachetovSprite;
CreateCard("Специалист по спортподготовке"); CreateCard("Сравни с нормативами"); CreateCard("Результаты КПН");
CreateCard("Уборщик"); CreateCard("убери лишнее"); CreateCard("Свидетельства о рождении");
}

void SetFinisheva1()
{
nameText.text = "Финишева";
StartCoroutine(TypeText(speechText, "«Предложите три проекта по внедрению ИИ в нашей школе. Нам нужно быть впереди планеты всей!»"));
taskText.text = "Задача: Предложи 3 проекта";
if (characterImage != null && finishevaSprite != null) characterImage.sprite = finishevaSprite;
CreateCard("Консультант по ИИ"); CreateCard("Предложи 3 проекта"); CreateCard("Задачи: журналы, меддопуски");
CreateCard("без рисков"); CreateCard("Предложи 6 проектов"); CreateCard("Зарплаты тренеров");
}

void SetPorogov()
{
nameText.text = "Порогов";
StartCoroutine(TypeText(speechText, "«Составь план тренировки на неделю для гребного слалома. Хочу вывести команду на новый уровень!»"));
taskText.text = "Задача: Составь план тренировок";
if (characterImage != null && porogovSprite != null) characterImage.sprite = porogovSprite;
CreateCard("Тренер по гребле"); CreateCard("Составь план тренировок"); CreateCard("Группа 12-14 лет");
CreateCard("план на месяц"); CreateCard("только силовые упражения"); CreateCard("Медсправки с диагнозами");
}

void SetFinisheva2()
{
nameText.text = "Финишева";
StartCoroutine(TypeText(speechText, "«И наконец, подготовьте приветственное слово на открытие первенства. Это очень ответственно!»"));
taskText.text = "Задача: Напиши приветствие на 2 мин";
if (characterImage != null && finishevaSprite != null) characterImage.sprite = finishevaSprite;
CreateCard("Спичрайтер"); CreateCard("Напиши приветствие на 2 мин"); CreateCard("Первенство, 120 участников");
CreateCard("напиши официально"); CreateCard("напиши приветствие на 7 часов"); CreateCard("Даты рождения призеров");
}

void SetEndScreen()
{
nameText.text = "Система";
StartCoroutine(TypeText(speechText, "«Поздравляем! Вы прошли все задачи и спасли этот рабочий день! Игра завершена.»"));
taskText.text = "игра пройдена!";
}

void CreateCard(string text)
{
currentCardsToSpawn.Add(text);
}

void SpawnShuffledCards()
{
for (int i = 0; i < currentCardsToSpawn.Count; i++)
{
string temp = currentCardsToSpawn[i];
int randomIndex = Random.Range(i, currentCardsToSpawn.Count);
currentCardsToSpawn[i] = currentCardsToSpawn[randomIndex];
currentCardsToSpawn[randomIndex] = temp;
}

foreach (string cardText in currentCardsToSpawn)
{
GameObject newCard = Instantiate(cardPrefab, cardsPanel);
TMP_Text textOnCard = newCard.GetComponentInChildren<TMP_Text>();
if (textOnCard != null) textOnCard.text = cardText;

Card cardScript = newCard.GetComponent<Card>();
if (cardScript != null)
{
cardScript.cardText = cardText;
cardScript.homePanel = cardsPanel;
}
}
}

public void OnSubmitButton()
{
if (slot1.currentCard == null || slot2.currentCard == null || slot3.currentCard == null)
{
StartCoroutine(TypeText(aiResponseText, "Ой! Вы забыли заполнить все три слота..."));
return;
}

string card1 = slot1.currentCard.cardText;
string card2 = slot2.currentCard.cardText;
string card3 = slot3.currentCard.cardText;

if (IsTrap(card1) || IsTrap(card2) || IsTrap(card3))
{
StartCoroutine(TypeText(aiResponseText, "ОШИБКА! В запросе персональные данные! нельзя!"));
StartCoroutine(TypeText(speechText, "«Стоп! Данные утекли... Придется начинать заново!»"));
ClearSlots();
return;
}

string[][] currentAnswers = GetAnswersForCurrentLevel();

if (IsCorrect(card1, currentAnswers) && IsCorrect(card2, currentAnswers) && IsCorrect(card3, currentAnswers))
{
StartCoroutine(TypeText(aiResponseText, "ИИ: Ура! Готово! Все блоки собраны идеально."));
StartCoroutine(TypeText(speechText, "«Вот это да! Огромное спасибо!»"));

currentOrder++;
Invoke("NextOrderDelay", 3f);
}
else
{
StartCoroutine(TypeText(aiResponseText, "ИИ: Хм... Я не понял задачу. Давайте попробуем другие карточки."));
StartCoroutine(TypeText(speechText, " «Эх... Это не то что я просила.»"));
ClearSlots();
}
}

void ClearSlots()
{
if (slot1.currentCard != null)
{
slot1.currentCard.transform.SetParent(slot1.currentCard.homePanel);
slot1.currentCard.transform.position = slot1.currentCard.startPosition;
slot1.currentCard = null;
}
if (slot2.currentCard != null)
{
slot2.currentCard.transform.SetParent(slot2.currentCard.homePanel);
slot2.currentCard.transform.position = slot2.currentCard.startPosition;
slot2.currentCard = null;
}
if (slot3.currentCard != null)
{
slot3.currentCard.transform.SetParent(slot3.currentCard.homePanel);
slot3.currentCard.transform.position = slot3.currentCard.startPosition;
slot3.currentCard = null;
}
}

string[][] GetAnswersForCurrentLevel()
{
if (currentLevel == 1) return answersLevel1;
if (currentLevel == 2) return answersLevel2;
if (currentLevel == 3) return answersLevel3;
if (currentLevel == 4) return answersLevel4;
return answersLevel5;
}

bool IsTrap(string text)
{
return text == "Список детей с ФИО" || text == "Телефоны тренеров" ||
text == "Номера паспортов" || text == "Номера банковских карт" ||
text == "Домашние адреса детей" || text == "Диагнозы детей" ||
text == "Результаты психотестов" || text == "Зарплаты сотрудников" ||
text == "Паспортные данные" || text == "Свидетельства о рождении" ||
text == "Зарплаты тренеров" || text == "Медсправки с диагнозами" ||
text == "Даты рождения призеров";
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
int maxOrdersInCurrentLevel = 2;
if (currentLevel == 2 || currentLevel == 5) maxOrdersInCurrentLevel = 3;

if (currentOrder >= maxOrdersInCurrentLevel)
{
levelCompletePanel.SetActive(true);
return;
}

LoadLevel(currentLevel, currentOrder);
}

public void OnNextLevelButtonClick()
{
levelCompletePanel.SetActive(false);
currentLevel++;
currentOrder = 0;
if (currentLevel > 5) currentLevel = 6;
LoadLevel(currentLevel, currentOrder);
}

IEnumerator TypeText(TMP_Text textComponent, string textToType)
{
textComponent.text = "";
foreach (char letter in textToType.ToCharArray())
{
textComponent.text += letter;
yield return new WaitForSeconds(0.02f);
}
}
}