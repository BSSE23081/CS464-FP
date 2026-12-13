using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public HumanController human;
    public GhostController ghost;
    public int modeNumber = 1;
    public string modeName = "Mode 1: Tutorial";
    public int relicsNeeded = 3;

    [HideInInspector] public int relics;
    [HideInInspector] public float modeTime;
    [HideInInspector] public bool modeComplete;
    [HideInInspector] public bool ghostMode;

    HashSet<string> keys = new HashSet<string>();
    string message = ""; float messageUntil;
    float bestTime; bool newBest;
    AudioListener humanListener, ghostListener;

    string BestKey { get { return "BestTime_Mode" + modeNumber; } }

    void Awake() { I = this; }

    void Start()
    {
        if (human == null) human = FindFirstObjectByType<HumanController>();
        if (ghost == null) ghost = FindFirstObjectByType<GhostController>();
        if (human == null || ghost == null) return;

        int hl = LayerMask.NameToLayer("Human"), gl = LayerMask.NameToLayer("Ghost");
        if (hl >= 0 && gl >= 0) Physics.IgnoreLayerCollision(hl, gl, true);

        bestTime = PlayerPrefs.GetFloat(BestKey, 0f);
        human.cam.rect = new Rect(0, 0, 1, 1);
        ghost.cam.rect = new Rect(0, 0, 1, 1);

        humanListener = human.cam.GetComponent<AudioListener>();
        if (humanListener == null) humanListener = human.cam.gameObject.AddComponent<AudioListener>();
        ghostListener = ghost.cam.GetComponent<AudioListener>();
        if (ghostListener == null) ghostListener = ghost.cam.gameObject.AddComponent<AudioListener>();

        SetGhostMode(false);
    }

    void SetGhostMode(bool g)
    {
        if (g && !ghostMode)
        {
            // Ghost wahin se shuru hota hai jahan Human khada hai
            ghost.gameObject.SetActive(true);
            var cc = ghost.GetComponent<CharacterController>();
            cc.enabled = false;
            ghost.transform.position = human.transform.position + human.transform.forward * 0.8f;
            ghost.transform.rotation = human.transform.rotation;
            cc.enabled = true;
            ghost.ResetLook();
        }
        ghostMode = g;
        human.active = !g;
        ghost.active = g;
        human.cam.enabled = !g;
        ghost.cam.enabled = g;
        humanListener.enabled = !g;
        ghostListener.enabled = g;
        if (!g) ghost.gameObject.SetActive(false);
    }

    void Update()
    {
        if (human == null || ghost == null) return;
        if (!modeComplete) modeTime += Time.deltaTime;

        if (!modeComplete && (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.Q)))
            SetGhostMode(!ghostMode);

        if (modeComplete && Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        if (Time.time > messageUntil) message = "";
    }

    public void Say(string m, float t = 2.5f) { message = m; messageUntil = Time.time + t; }
    public void AddRelic() { relics++; Say("Relic " + relics + " / " + relicsNeeded); }
    public bool AllRelics() { return relics >= relicsNeeded; }
    public bool HasKey(string k) { return keys.Contains(k); }
    public void AddKey(string k) { keys.Add(k); Say("Key found"); }

    public void CompleteMode()
    {
        if (modeComplete) return;
        modeComplete = true;
        if (bestTime <= 0f || modeTime < bestTime)
        {
            bestTime = modeTime; newBest = true;
            PlayerPrefs.SetFloat(BestKey, bestTime); PlayerPrefs.Save();
        }
    }

    GUIStyle Style(int size, TextAnchor a, Color c)
    {
        var s = new GUIStyle(GUI.skin.label); s.fontSize = size; s.alignment = a; s.normal.textColor = c; return s;
    }

    string Fmt(float t) { return ((int)(t / 60f)).ToString("00") + ":" + ((int)(t % 60f)).ToString("00"); }

    void OnGUI()
    {
        if (human == null || ghost == null)
        {
            GUI.Label(new Rect(10, 6, 800, 30), "Human ya Ghost nahi mila. Tools > Haunted Duo > 2 - Create Players and Cameras chalayen.", Style(16, TextAnchor.MiddleLeft, Color.red));
            return;
        }
        float w = Screen.width, h = Screen.height;
        string prompt = ghostMode ? ghost.prompt : human.prompt;

        // top bar
        GUI.Label(new Rect(w / 2 - 100, 6, 200, 28), Fmt(modeTime), Style(22, TextAnchor.MiddleCenter, Color.white));
        if (bestTime > 0f)
            GUI.Label(new Rect(w / 2 - 100, 32, 200, 22), "Best " + Fmt(bestTime), Style(14, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.6f)));
        GUI.Label(new Rect(14, 36, 500, 24), modeName + "   [" + (ghostMode ? "GHOST" : "HUMAN") + "]", Style(15, TextAnchor.MiddleLeft, new Color(1, 1, 1, 0.8f)));

        for (int i = 0; i < relicsNeeded; i++)
        {
            GUI.color = i < relics ? new Color(1f, 0.75f, 0.2f) : new Color(1, 1, 1, 0.25f);
            GUI.DrawTexture(new Rect(14 + i * 26, 10, 20, 20), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
        if (keys.Count > 0)
        {
            GUI.color = new Color(1f, 0.9f, 0.3f);
            GUI.DrawTexture(new Rect(w - 44, 12, 28, 12), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        // crosshair (Human) / energy bar (Ghost)
        if (!ghostMode)
        {
            GUI.color = new Color(1, 1, 1, 0.6f);
            GUI.DrawTexture(new Rect(w / 2 - 2, h / 2 - 2, 4, 4), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        else
        {
            float f = Mathf.Clamp01(ghost.energy / ghost.maxEnergy);
            GUI.color = new Color(0, 0, 0, 0.6f);
            GUI.DrawTexture(new Rect(w / 2 - 102, h - 32, 204, 14), Texture2D.whiteTexture);
            GUI.color = ghost.phasing ? new Color(0.5f, 0.9f, 1f) : new Color(0.3f, 0.6f, 1f);
            GUI.DrawTexture(new Rect(w / 2 - 100, h - 30, 200 * f, 10), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.color = new Color(0.4f, 0.7f, 1f, 0.12f);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        if (!string.IsNullOrEmpty(prompt))
            GUI.Label(new Rect(w / 2 - 100, h / 2 + 30, 200, 30), "[" + prompt + "]", Style(20, TextAnchor.MiddleCenter, Color.white));
        if (!string.IsNullOrEmpty(message))
            GUI.Label(new Rect(w / 2 - 200, 70, 400, 30), message, Style(22, TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.3f)));

        if (Time.timeSinceLevelLoad < 25f)
        {
            string hint = ghostMode
                ? "WASD move   Mouse look   Hold Shift: phase through walls   E use   Tab: back to Human"
                : "WASD move   Mouse look   E use   F torch   Shift run   Tab: switch to Ghost";
            GUI.Label(new Rect(10, h - 28, w - 20, 24), hint, Style(14, TextAnchor.MiddleLeft, new Color(1, 1, 1, 0.7f)));
        }

        if (modeComplete)
        {
            GUI.color = new Color(0, 0, 0, 0.65f);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(0, h / 2 - 70, w, 40), "MODE COMPLETE", Style(34, TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.3f)));
            GUI.Label(new Rect(0, h / 2 - 20, w, 30), "Time " + Fmt(modeTime) + (newBest ? "   NEW BEST" : "   Best " + Fmt(bestTime)), Style(22, TextAnchor.MiddleCenter, Color.white));
            GUI.Label(new Rect(0, h / 2 + 24, w, 30), "Press R to restart", Style(18, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.8f)));
        }
    }
}