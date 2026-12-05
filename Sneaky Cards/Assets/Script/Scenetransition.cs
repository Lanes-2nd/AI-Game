
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionZone : MonoBehaviour
{
    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName;

    [Header("Game Flow")]
    [SerializeField] private GameFlowManager gameFlowManager;

    [Header("Final Win Screen")]
    [SerializeField] private bool isFinalLevel = false;
    [SerializeField] private GameObject finalWinScreen;

    private bool isTransitioning = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isTransitioning)
            return;

        // Only detect the player.
        if (other.GetComponent<CharacterController>() == null)
            return;

        isTransitioning = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (isFinalLevel)
        {
            if (finalWinScreen != null)
            {
                finalWinScreen.SetActive(true);
            }
            else
            {
                Debug.LogError("Final Win Screen is not assigned!");
            }

            return;
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
