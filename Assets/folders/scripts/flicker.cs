using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public float minIntensity = 0.8f, maxIntensity = 3f, speed = 6f;
    public float blackoutChancePerSecond = 0.04f, blackoutMin = 0.15f, blackoutMax = 1.2f;
    public AudioClip blackoutSound;

    Light l;
    float seed, offUntil;

    void Start() { l = GetComponent<Light>(); seed = Random.value * 100f; }

    void Update()
    {
        if (Time.time < offUntil) { l.enabled = false; return; }
        l.enabled = true;
        if (Random.value < blackoutChancePerSecond * Time.deltaTime)
        {
            offUntil = Time.time + Random.Range(blackoutMin, blackoutMax);
            if (blackoutSound != null) AudioSource.PlayClipAtPoint(blackoutSound, transform.position, 0.6f);
        }
        l.intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.PerlinNoise(seed, Time.time * speed));
    }
}