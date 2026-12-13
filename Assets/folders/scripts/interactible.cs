using UnityEngine;

public enum InteractKind { Relic, Safe, Door, GhostSwitch, Key }

public class Interactable : MonoBehaviour
{
    public InteractKind kind;
    public string keyId = "";
    public Transform pivot;
    public float openAngle = 90f;
    public GameObject[] revealOnUse;
    public GameObject[] hideOnUse;
    public AudioClip sound;

    bool used, opening;
    float cur;

    public bool CanUse(bool ghost)
    {
        if (used) return false;
        return kind == InteractKind.GhostSwitch ? ghost : !ghost;
    }

    public string Prompt(bool ghost) { return "E"; }

    public void Use(bool ghost)
    {
        var gm = GameManager.I;
        if (used || gm == null) return;
        switch (kind)
        {
            case InteractKind.Relic:
                used = true; gm.AddRelic(); Play(); gameObject.SetActive(false);
                break;
            case InteractKind.Safe:
                if (!gm.AllRelics()) { gm.Say("Locked"); return; }
                used = true; opening = true; Play(); Reveal();
                break;
            case InteractKind.Key:
                used = true; gm.AddKey(keyId); Play(); gameObject.SetActive(false);
                break;
            case InteractKind.Door:
                if (keyId != "" && !gm.HasKey(keyId)) { gm.Say("Locked"); return; }
                used = true; opening = true; Play();
                if (keyId == "Key_Kitchen") gm.CompleteMode();
                break;
            case InteractKind.GhostSwitch:
                used = true; Play(); Reveal();
                break;
        }
    }

    void Reveal()
    {
        foreach (var g in revealOnUse) if (g) g.SetActive(true);
        foreach (var g in hideOnUse) if (g) g.SetActive(false);
    }

    void Play() { if (sound) AudioSource.PlayClipAtPoint(sound, transform.position, 1f); }

    void Update()
    {
        if ((kind == InteractKind.Door || kind == InteractKind.Safe) && opening && pivot != null)
        {
            cur = Mathf.MoveTowards(cur, openAngle, 90f * Time.deltaTime);
            pivot.localRotation = Quaternion.Euler(0, cur, 0);
            if (Mathf.Approximately(cur, openAngle)) opening = false;
        }
    }
}