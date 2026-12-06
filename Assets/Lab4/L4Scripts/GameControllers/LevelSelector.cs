using UnityEngine;

public class LevelSelector : MonoBehaviour
{
    public void OnMap1Pressed()
    {
        MenuSoundManager.Instance.PlayClickAndLoad("Map1");
    }
    public void OnMap2Pressed()
    {
        MenuSoundManager.Instance.PlayClickAndLoad("Map2");
    }
    public void OnMap3Pressed()
    {
        MenuSoundManager.Instance.PlayClickAndLoad("Map3");
    }
}
