
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "Test";

    [Header("Tutorial")]
    [SerializeField] private GameObject tutorialImage;
    [SerializeField] private float tutorialDuration = 5f;

    private bool isStartingGame = false;

    private void Start()
    {
        if (tutorialImage != null)
            tutorialImage.SetActive(false);
    }

    public void PlayGame()
    {
        if (isStartingGame)
            return;

        isStartingGame = true;

        StartCoroutine(ShowTutorial());
    }

    private IEnumerator ShowTutorial()
    {
        if (tutorialImage != null)
        {
            tutorialImage.SetActive(true);

            yield return new WaitForSecondsRealtime(tutorialDuration);
        }

        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
