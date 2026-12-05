
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    [Header("Level Settings")]
    public int levelNumber = 1;
    public string nextLevelSceneName = "Level2";
    public string titleScreenSceneName = "HomeScreenBackgroundPlaceholder";

    [Header("Stealth")]
    public Behaviour[] stealthBehavioursToDisable;

    [Header("Card Game")]
    public GameObject cardGameRoot;

    [Header("Portal Transition")]
    public GameObject portalTransition;
    public float portalTransitionDuration = 2f;

    [Header("Tutorial")]
    public GameObject tutorialPanel;

    [Header("Final Game Screen")]
    public GameObject finalWinScreen;

    private bool transitionStarted = false;

    private const string TutorialKey = "CardGameTutorialSeen";

    private void Awake()
    {
        // Make sure the card game is hidden when the level starts.
        if (cardGameRoot != null)
            cardGameRoot.SetActive(false);

        if (portalTransition != null)
            portalTransition.SetActive(false);

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        if (finalWinScreen != null)
            finalWinScreen.SetActive(false);
    }

    // Called when a guard fully detects the player.
    public void PlayerDetected()
    {
        if (transitionStarted)
            return;

        transitionStarted = true;

        Debug.Log("PLAYER DETECTED! Starting portal transition.");

        // Stop stealth gameplay.
        foreach (Behaviour behaviour in stealthBehavioursToDisable)
        {
            if (behaviour != null)
                behaviour.enabled = false;
        }

        // Unlock the mouse for the card game.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(PortalTransition());
    }

    private IEnumerator PortalTransition()
    {
        if (portalTransition != null)
            portalTransition.SetActive(true);

        yield return new WaitForSecondsRealtime(portalTransitionDuration);

        if (portalTransition != null)
            portalTransition.SetActive(false);

        if (!PlayerPrefs.HasKey(TutorialKey) && tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);

            // Show tutorial for 8 seconds
            yield return new WaitForSecondsRealtime(8f);

            tutorialPanel.SetActive(false);

            PlayerPrefs.SetInt(TutorialKey, 1);
            PlayerPrefs.Save();
        }

        StartCardGame();
    }

    // Connect this method to the tutorial's Play button.
    public void ContinueFromTutorial()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        // Remember that the player has seen the tutorial.
        PlayerPrefs.SetInt(TutorialKey, 1);
        PlayerPrefs.Save();

        StartCardGame();
    }

    private void StartCardGame()
    {
        Debug.Log("Starting Card Game!");

        if (cardGameRoot != null)
        {
            cardGameRoot.SetActive(true);
        }
        else
        {
            Debug.LogError("Card Game Root is not assigned!");
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // The card GameManager will call this after the player wins.
    public void CardGameWon()
    {
        Debug.Log("PLAYER WON THE CARD GAME!");

        if (levelNumber == 1)
        {
            Debug.Log("Loading Level 2...");

            if (string.IsNullOrEmpty(nextLevelSceneName))
            {
                Debug.LogError("Next Level Scene Name is missing!");
                return;
            }

            SceneManager.LoadScene(nextLevelSceneName);
        }
        else if (levelNumber == 2)
        {
            Debug.Log("PLAYER COMPLETED THE GAME!");

            if (finalWinScreen != null)
            {
                finalWinScreen.SetActive(true);
            }
            else
            {
                Debug.LogError("Final Win Screen is not assigned!");
            }
        }
    }

    public void ReturnToTitleScreen()
    {

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(titleScreenSceneName);
    }
}
