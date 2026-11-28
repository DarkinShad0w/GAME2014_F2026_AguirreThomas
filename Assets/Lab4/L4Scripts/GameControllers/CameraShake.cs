using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private float intensity = 2f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private float frequency = 2f;

    private CinemachineBasicMultiChannelPerlin perlin;
    private float timer;
    private float currentDuration;
    private float currentIntensity;

    private void Awake()
    {
        perlin = GetComponent<CinemachineBasicMultiChannelPerlin>();
        perlin.AmplitudeGain = 0f;
    }

    public void Shake()
    {
        ShakeCustom(intensity, duration);
    }

    public void ShakeCustom(float shakeIntensity, float shakeDuration)
    {
        currentIntensity = shakeIntensity;
        currentDuration = Mathf.Max(shakeDuration, 0.01f);
        timer = currentDuration;
        perlin.FrequencyGain = frequency;
    }

    void Update()
    {
        if (timer <= 0f)
            return;

        timer -= Time.deltaTime;
        float t = Mathf.Clamp01(timer / currentDuration);
        perlin.AmplitudeGain = currentIntensity * t;

        if (timer <= 0f)
            perlin.AmplitudeGain = 0f;
    }
}
