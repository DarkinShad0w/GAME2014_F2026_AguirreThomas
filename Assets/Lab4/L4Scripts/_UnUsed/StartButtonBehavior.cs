using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButtonBehavior : MonoBehaviour
{
    [SerializeField] public GameObject LevelSelector;
    [SerializeField] public GameObject StartPanel;
    public void OnStartButtonPressed()
    {
        MenuSoundManager.Instance.PlayClick();
        LevelSelector.SetActive(true);
        StartPanel.SetActive(false);
    }
}
