using UnityEngine;

public class HorrorAudio : MonoBehaviour
{
    public AudioClip ambientLoop;
    public AudioClip[] randomSounds;   // whisper, creak, door slam, distant voice, footsteps
    public float minGap = 8f, maxGap = 20f, volume = 0.8f;

    Transform listener;
    float next;

    void Start()
    {
        if (ambientLoop != null)
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.clip = ambientLoop; a.loop = true; a.volume = 0.35f; a.spatialBlend = 0f; a.Play();
        }
        var h = FindFirstObjectByType<HumanController>();
        if (h != null) listener = h.transform;
        next = Time.time + Random.Range(minGap, maxGap);
    }

    void Update()
    {
        if (randomSounds == null || randomSounds.Length == 0 || listener == null) return;
        if (Time.time < next) return;
        var clip = randomSounds[Random.Range(0, randomSounds.Length)];
        if (clip != null)
        {
            Vector2 c = Random.insideUnitCircle.normalized * Random.Range(4f, 9f);
            Vector3 pos = listener.position + new Vector3(c.x, Random.Range(0.3f, 2f), c.y);
            AudioSource.PlayClipAtPoint(clip, pos, volume);
        }
        next = Time.time + Random.Range(minGap, maxGap);
    }
}