using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
#if UNITY_RENDER_PIPELINE_URP
using UnityEngine.Rendering.Universal;
#endif

public static class HauntedSetup
{
    const string MatDir = "Assets/Materials/Gen";
    static int lPhase, lVision, lHuman, lGhost;

    // ---------- helpers ----------
    static int Layer(string name)
    {
        int ex = LayerMask.NameToLayer(name);
        if (ex >= 0) return ex;
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tm.FindProperty("layers");
        for (int i = 8; i < 32; i++)
        {
            var p = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(p.stringValue)) { p.stringValue = name; tm.ApplyModifiedProperties(); return i; }
        }
        return 0;
    }

    static void Layers()
    {
        lHuman = Layer("Human"); lGhost = Layer("Ghost"); lPhase = Layer("PhaseWall");
        Layer("Ground"); lVision = Layer("GhostVision");
    }

    static Material Mat(string name, Color c, Color? emit = null)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder("Assets/Materials", "Gen");
        string path = MatDir + "/H_" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", c); m.SetColor("_Color", c);
        if (emit.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emit.Value);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 lp, Vector3 sc, Material m, int layer = 0, bool col = true)
    {
        var g = GameObject.CreatePrimitive(t);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = lp; g.transform.localScale = sc;
        g.layer = layer;
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (!col) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    static void PointLight(Transform parent, string name, Vector3 lp, Color c, float range, float intensity)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = lp;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point; l.color = c; l.range = range; l.intensity = intensity; l.shadows = LightShadows.None;
    }

    // ---------- PLAYERS ----------
    static GameObject Rig(string name, int layer, Vector3 pos, Rect rect, int mask, bool listener, out Camera cam)
    {
        var go = new GameObject(name);
        go.layer = layer;
        go.transform.position = pos;
        var cc = go.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0, 0.9f, 0); cc.stepOffset = 0.35f; cc.skinWidth = 0.04f;

        var cg = new GameObject("Cam");
        cg.transform.SetParent(go.transform, false);
        cg.transform.localPosition = new Vector3(0, 1.6f, 0);
        cam = cg.AddComponent<Camera>();
        cam.rect = rect; cam.fieldOfView = 70; cam.nearClipPlane = 0.05f;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
        cam.cullingMask = mask;
        if (listener) { cg.AddComponent<AudioListener>(); cg.tag = "MainCamera"; }
#if UNITY_RENDER_PIPELINE_URP
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
#endif
        return go;
    }

    [MenuItem("Tools/Haunted Duo/2 - Create Players and Cameras")]
    static void Players()
    {
        Layers();
        foreach (var n in new[] { "Human", "Ghost", "Main Camera", "GameManager" })
        {
            GameObject o;
            while ((o = GameObject.Find(n)) != null) Object.DestroyImmediate(o);
        }
        var hs = GameObject.Find("Human_Spawn"); var gs = GameObject.Find("Ghost_Spawn");
        Vector3 hp = hs != null ? hs.transform.position : new Vector3(-2, 1.1f, -10);
        Vector3 gp = gs != null ? gs.transform.position : new Vector3(2, 1.1f, -10);
        hp.y = 0.05f; gp.y = 0.05f;

        Camera hc, gc;
        var human = Rig("Human", lHuman, hp, new Rect(0, 0, 0.5f, 1), ~((1 << lVision) | (1 << lHuman)), true, out hc);
        Prim(PrimitiveType.Capsule, "Body", human.transform, new Vector3(0, 0.9f, 0), new Vector3(0.6f, 0.9f, 0.6f), Mat("HumanBody", new Color(0.25f, 0.3f, 0.4f)), lHuman, false);
        var torchGo = new GameObject("Torch");
        torchGo.transform.SetParent(hc.transform, false);
        torchGo.transform.localPosition = new Vector3(0.2f, -0.15f, 0.25f);
        var tl = torchGo.AddComponent<Light>();
        tl.type = LightType.Spot; tl.range = 14; tl.spotAngle = 55; tl.innerSpotAngle = 25; tl.intensity = 8;
        tl.color = new Color(1f, 0.92f, 0.7f); tl.shadows = LightShadows.Soft;
        var tm = Prim(PrimitiveType.Cylinder, "TorchModel", hc.transform, new Vector3(0.28f, -0.28f, 0.5f), new Vector3(0.07f, 0.14f, 0.07f), Mat("Torch", new Color(0.25f, 0.25f, 0.28f)), 0, false);
        tm.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var hcon = human.AddComponent<HumanController>();
        hcon.cam = hc; hcon.torch = tl;

        var ghost = Rig("Ghost", lGhost, gp, new Rect(0.5f, 0, 0.5f, 1), ~(1 << lGhost), false, out gc);
        Prim(PrimitiveType.Capsule, "Body", ghost.transform, new Vector3(0, 0.9f, 0), new Vector3(0.6f, 0.9f, 0.6f), Mat("GhostBody", new Color(0.6f, 0.8f, 1f), new Color(0.3f, 0.6f, 1f) * 1.2f), lGhost, false);
        PointLight(ghost.transform, "GhostGlow", new Vector3(0, 1.2f, 0), new Color(0.5f, 0.7f, 1f), 7f, 2.5f);
        var gcon = ghost.AddComponent<GhostController>();
        gcon.cam = gc;

        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        gm.human = hcon; gm.ghost = gcon;

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Players created. Ab Tools > Haunted Duo > 3 - Build Level 1 Content chalayen.");
    }

    // ---------- LEVEL 1 ----------
    static void Door(Transform root, string name, Vector3 hinge, Vector3 leafLocal, Vector3 size, float angle, string key)
    {
        var piv = new GameObject(name + "_Pivot");
        piv.transform.SetParent(root, false);
        piv.transform.position = hinge;
        var leaf = Prim(PrimitiveType.Cube, name, piv.transform, leafLocal, size, Mat("DoorLeaf", new Color(0.2f, 0.11f, 0.06f)), lPhase);
        var it = leaf.AddComponent<Interactable>();
        it.kind = InteractKind.Door; it.keyId = key; it.pivot = piv.transform; it.openAngle = angle;
    }

    static GameObject Relic(Transform root, string name, Vector3 pos)
    {
        var r = Prim(PrimitiveType.Cube, name, root, pos, new Vector3(0.16f, 0.16f, 0.16f), Mat("Relic", new Color(0.8f, 0.55f, 0.1f), new Color(1f, 0.6f, 0.1f) * 2f));
        r.transform.rotation = Quaternion.Euler(45, 45, 0);
        Object.DestroyImmediate(r.GetComponent<Collider>());
        var sc = r.AddComponent<SphereCollider>(); sc.radius = 2.5f;
        PointLight(r.transform, "Glow", Vector3.zero, new Color(1f, 0.7f, 0.2f), 3f, 1.2f);
        var it = r.AddComponent<Interactable>(); it.kind = InteractKind.Relic;
        return r;
    }

    static void Orb(Transform root, string name, Vector3 pos)
    {
        Prim(PrimitiveType.Sphere, name, root, pos, new Vector3(0.3f, 0.3f, 0.3f), Mat("Orb", new Color(0.3f, 0.8f, 1f), new Color(0.2f, 0.8f, 1f) * 3f), lVision, false);
    }

    static void Spider(Transform root, string name, Vector3 pos, Vector2 mn, Vector2 mx)
    {
        var s = new GameObject(name);
        s.transform.SetParent(root, false);
        s.transform.position = pos;
        var c = s.AddComponent<SpiderCrawler>();
        c.minXZ = mn; c.maxXZ = mx;
    }

    [MenuItem("Tools/Haunted Duo/3 - Build Level 1 Content")]
    static void Level1()
    {
        Layers();
        var old = GameObject.Find("Level1");
        if (old != null) Object.DestroyImmediate(old);
        var rootGo = new GameObject("Level1");
        var root = rootGo.transform;

        // Darwaze: kitchen (Level 1 ki chabi), stair hall aur dining (aage ke levels)
        Door(root, "Door_Kitchen", new Vector3(8, 0, -9.1f), new Vector3(0, 1.7f, 1.1f), new Vector3(0.12f, 3.4f, 2.2f), 90f, "Key_Kitchen");
        Door(root, "Door_StairHall", new Vector3(-1.5f, 0, -2), new Vector3(1.5f, 1.7f, 0), new Vector3(3f, 3.4f, 0.12f), -90f, "Key_StairHall");
        Door(root, "Door_Dining", new Vector3(-15.1f, 0, -2), new Vector3(1.1f, 1.7f, 0), new Vector3(2.2f, 3.4f, 0.12f), -90f, "Key_Dining");

        // Relics
        Relic(root, "Relic_1", new Vector3(-4.7f, 0.25f, -10.6f));        // ulti table ke neeche
        Relic(root, "Relic_2", new Vector3(-17.5f, 0.25f, -3.4f));        // library shelf ke paas
        Relic(root, "Relic_3", new Vector3(-13f, 1.05f, -8f));            // cage mein

        // Cage (sirf Ghost ka switch isay hata sakta hai)
        var metal = Mat("Metal", new Color(0.08f, 0.08f, 0.09f));
        var cage = new GameObject("Cage_Relic3");
        cage.transform.SetParent(root, false);
        cage.transform.position = new Vector3(-13, 0.9f, -8);
        var bc = cage.AddComponent<BoxCollider>();
        bc.size = new Vector3(0.6f, 0.6f, 0.6f); bc.center = new Vector3(0, 0.3f, 0);
        foreach (float sx in new[] { -0.27f, 0.27f })
            foreach (float sz in new[] { -0.27f, 0.27f })
                Prim(PrimitiveType.Cube, "Bar", cage.transform, new Vector3(sx, 0.3f, sz), new Vector3(0.04f, 0.6f, 0.04f), metal, 0, false);
        Prim(PrimitiveType.Cube, "Top", cage.transform, new Vector3(0, 0.6f, 0), new Vector3(0.6f, 0.04f, 0.6f), metal, 0, false);

        // Sealed closet (sirf Ghost andar ja sakta hai) aur switch
        var wallM = Mat("ClosetWall", new Color(0.12f, 0.1f, 0.09f));
        Prim(PrimitiveType.Cube, "Closet_East", root, new Vector3(-17.85f, 1.7f, -12.85f), new Vector3(0.2f, 3.4f, 2f), wallM, lPhase);
        Prim(PrimitiveType.Cube, "Closet_North", root, new Vector3(-18.85f, 1.7f, -11.85f), new Vector3(2f, 3.4f, 0.2f), wallM, lPhase);
        var sw = Prim(PrimitiveType.Cube, "Ghost_Switch", root, new Vector3(-19.7f, 1.5f, -12.85f), new Vector3(0.12f, 0.5f, 0.5f), Mat("Switch", new Color(0.6f, 0.05f, 0.05f), new Color(1f, 0.1f, 0.1f) * 2f));
        var swi = sw.AddComponent<Interactable>();
        swi.kind = InteractKind.GhostSwitch;
        swi.hideOnUse = new[] { cage };
        PointLight(root, "Closet_RedLight", new Vector3(-18.8f, 2.2f, -12.9f), new Color(1f, 0.15f, 0.1f), 3.5f, 1.2f);

        // Safe (Mansion mein pehle se hai, usme chabi)
        var safe = GameObject.Find("Safe");
        if (safe != null)
        {
            var ex = safe.GetComponent<Interactable>();
            if (ex != null) Object.DestroyImmediate(ex);
            var si = safe.AddComponent<Interactable>();
            si.kind = InteractKind.Safe; si.keyId = "Key_Kitchen";
        }
        else Debug.LogWarning("Safe object nahi mila. Pehle Tools > Haunted Duo > Build Mansion chalayen.");

        // Ghost-only neeli orbs: sirf Ghost ko dikhti hain
        Orb(root, "Orb_Relic1", new Vector3(-4.7f, 1.1f, -10.6f));
        Orb(root, "Orb_Relic2", new Vector3(-17.5f, 1.1f, -3.4f));
        Orb(root, "Orb_Relic3", new Vector3(-13f, 2.2f, -8f));
        Orb(root, "Orb_Closet", new Vector3(-18.85f, 3.6f, -12.85f));
        Orb(root, "Orb_Safe", new Vector3(-10f, 2.2f, -12.5f));

        // Makriyan
        Spider(root, "Spider_1", new Vector3(-3, 0, -9), new Vector2(-7, -13), new Vector2(7, -3));
        Spider(root, "Spider_2", new Vector3(4, 0, -6), new Vector2(-7, -13), new Vector2(7, -3));
        Spider(root, "Spider_3", new Vector3(-14, 0, -10), new Vector2(-19, -13), new Vector2(-9, -3));
        Spider(root, "Spider_4", new Vector3(-12, 0, -5), new Vector2(-19, -13), new Vector2(-9, -3));

        // Darawni awazein (clips Inspector mein khud daalni hain)
        var au = new GameObject("HorrorAudio");
        au.transform.SetParent(root, false);
        au.AddComponent<HorrorAudio>();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Level 1 content ban gaya.");
    }
}