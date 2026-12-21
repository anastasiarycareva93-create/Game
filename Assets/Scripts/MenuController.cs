using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
public GameObject tutorialPanel;
public Button playButton;
public Button tutorialButton;
public Button quitButton;
public Button closeTutorialButton;

void Start()
{
tutorialPanel.SetActive(false);

playButton.onClick.AddListener(StartGame);
tutorialButton.onClick.AddListener(ShowTutorial);
quitButton.onClick.AddListener(QuitGame);
closeTutorialButton.onClick.AddListener(CloseTutorial);
}

void StartGame()
{
SceneManager.LoadScene("GameScene");
}

void ShowTutorial()
{
tutorialPanel.SetActive(true);
}

void CloseTutorial()
{
tutorialPanel.SetActive(false);
}

void QuitGame()
{
Application.Quit();
Debug.Log("Игра закрыта");
}
}