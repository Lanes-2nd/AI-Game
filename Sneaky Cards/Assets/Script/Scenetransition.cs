using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionZone : MonoBehaviour
{
    [SerializeField] private string nextSceneName;

    private bool isTransitioning = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isTransitioning)
            return;

        // Only detect the player
        if (other.GetComponent<CharacterController>() == null)
            return;

        isTransitioning = true;

        SceneManager.LoadScene(nextSceneName);
    }
}