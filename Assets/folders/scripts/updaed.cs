using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class Level1Update
{
    static Material Mat(string name, Color c, Color? emit = null)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder("Assets/Materials/Gen")) AssetDatabase.CreateFolder("Assets/Materials", "Gen");
        string path = "Assets/Materials/Gen/U_" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", c); m.SetColor("_Color", c);
        if (emit.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emit.Value); }
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Cube(string name, Transform parent, Vector3 lp, Vector3 sc, Material m, int layer = 0, bool col = true)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = lp; g.transform.localScale = sc;
        g.layer = layer;
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (!col) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    static void Kill(string n)
    {
        foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t == null || t.name != n) continue;
            if (EditorUtility.IsPersistent(t)) continue;
            if (!t.gameObject.scene.IsValid()) continue;
            Object.DestroyImmediate(t.gameObject);
        }
    }

    [MenuItem("Tools/Haunted Duo/4 - Update Level 1 (Safe + Ghost hint)")]
    static void Run()
    {
        foreach (var n in new[] { "Cage_Relic3", "Closet_East", "Closet_North", "Ghost_Switch", "Closet_RedLight",
                                  "Orb_Relic1", "Orb_Relic2", "Orb_Relic3", "Orb_Closet", "Orb_Safe",
                                  "Safe", "Safe_Unit", "Safe_GhostHint" })
            Kill(n);

        var root = GameObject.Find("Level1");
        if (root == null) root = new GameObject("Level1");

        var steel = Mat("SafeSteel", new Color(0.07f, 0.07f, 0.08f));
        var doorM = Mat("SafeDoor", new Color(0.13f, 0.13f, 0.14f));
        var inner = Mat("SafeInner", new Color(0.02f, 0.02f, 0.02f));
        var keyM = Mat("KeyGold", new Color(0.8f, 0.6f, 0.1f), new Color(1f, 0.75f, 0.2f) * 2f);
        var orbM = Mat("OrbBlue", new Color(0.3f, 0.8f, 1f), new Color(0.2f, 0.8f, 1f) * 3f);

        // Safe (khokhli box, samne darwaza)
        var safe = new GameObject("Safe_Unit");
        safe.transform.SetParent(root.transform, false);
        safe.transform.position = new Vector3(-10f, 0f, -12.5f);
        var t = safe.transform;
        Cube("Back", t, new Vector3(0, 0.65f, -0.41f), new Vector3(1.2f, 1.3f, 0.08f), inner);
        Cube("Left", t, new Vector3(-0.56f, 0.65f, 0), new Vector3(0.08f, 1.3f, 0.9f), steel);
        Cube("Right", t, new Vector3(0.56f, 0.65f, 0), new Vector3(0.08f, 1.3f, 0.9f), steel);
        Cube("Top", t, new Vector3(0, 1.26f, 0), new Vector3(1.2f, 0.08f, 0.9f), steel);
        Cube("Bottom", t, new Vector3(0, 0.04f, 0), new Vector3(1.2f, 0.08f, 0.9f), inner);

        var piv = new GameObject("Safe_Pivot");
        piv.transform.SetParent(t, false);
        piv.transform.localPosition = new Vector3(-0.6f, 0f, 0.45f);
        var leaf = Cube("Safe_Door", piv.transform, new Vector3(0.6f, 0.65f, 0.02f), new Vector3(1.2f, 1.3f, 0.06f), doorM);
        Cube("Safe_Handle", piv.transform, new Vector3(1.0f, 0.65f, 0.06f), new Vector3(0.08f, 0.2f, 0.06f), steel, 0, false);
        var si = leaf.AddComponent<Interactable>();
        si.kind = InteractKind.Safe;
        si.pivot = piv.transform;
        si.openAngle = -100f;

        // Chabi (andar, safe khulne par nazar aaye)
        var key = new GameObject("Key_Item");
        key.transform.SetParent(t, false);
        key.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        key.transform.localRotation = Quaternion.Euler(0, 20, 0);
        Cube("KeyBar", key.transform, Vector3.zero, new Vector3(0.28f, 0.05f, 0.05f), keyM, 0, false);
        Cube("KeyHead", key.transform, new Vector3(-0.16f, 0, 0), new Vector3(0.12f, 0.12f, 0.05f), keyM, 0, false);
        var sc = key.AddComponent<SphereCollider>(); sc.radius = 0.35f;
        var lg = new GameObject("KeyGlow"); lg.transform.SetParent(key.transform, false);
        var gl = lg.AddComponent<Light>();
        gl.type = LightType.Point; gl.color = new Color(1f, 0.8f, 0.3f); gl.range = 4f; gl.intensity = 1.8f; gl.shadows = LightShadows.None;
        var ki = key.AddComponent<Interactable>();
        ki.kind = InteractKind.Key; ki.keyId = "Key_Kitchen";
        key.SetActive(false);
        si.revealOnUse = new[] { key };

        // Ghost ko neeli roshni (3 relics ke baad)
        int gv = LayerMask.NameToLayer("GhostVision");
        if (gv < 0) { Debug.LogWarning("GhostVision layer nahi mili. Tools > Haunted Duo > 2 - Create Players and Cameras chalayen."); gv = 0; }
        var hint = new GameObject("Safe_GhostHint");
        hint.transform.SetParent(root.transform, false);
        hint.transform.position = new Vector3(-10f, 0f, -12.5f);
        var vis = new GameObject("HintVisual");
        vis.transform.SetParent(hint.transform, false);

        var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "HintOrb"; orb.transform.SetParent(vis.transform, false);
        orb.transform.localPosition = new Vector3(0, 1.9f, 0); orb.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        orb.layer = gv; orb.GetComponent<Renderer>().sharedMaterial = orbM; Object.DestroyImmediate(orb.GetComponent<Collider>());

        var beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "HintBeam"; beam.transform.SetParent(vis.transform, false);
        beam.transform.localPosition = new Vector3(0, 2.3f, 0); beam.transform.localScale = new Vector3(0.12f, 2.3f, 0.12f);
        beam.layer = gv; beam.GetComponent<Renderer>().sharedMaterial = orbM; Object.DestroyImmediate(beam.GetComponent<Collider>());

        vis.SetActive(false);
        var gh = hint.AddComponent<GhostHint>();
        gh.target = vis;

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Level 1 update ho gaya: safe, chabi aur Ghost hint lag gaye.");
    }
}