using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelDoor : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "";
    [SerializeField] private float loadDelay = 0f;
    [SerializeField] private bool loopToFirstLevel = false;

    private bool loading;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (loading)
            return;

        if (other.GetComponentInParent<PlayerController>() == null)
            return;

        loading = true;
        StartCoroutine(LoadNextLevel());
    }

    private IEnumerator LoadNextLevel()
    {
        if (loadDelay > 0f)
            yield return new WaitForSeconds(loadDelay);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
            yield break;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else if (loopToFirstLevel)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            Debug.Log("LevelExit: this is the last level. Add more scenes to the build list or set Next Scene Name.", this);
            loading = false;
        }
    }
}
