using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButtonBehavior : MonoBehaviour
{
    public void OnRestartButtonPressed()
    {
        MenuSoundManager.Instance.PlayClickAndLoad("Start");
    }
}
