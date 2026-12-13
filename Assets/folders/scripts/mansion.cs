using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public static class MansionBuilder
{
    const float H = 4.7f, T = 0.3f, DH = 3.4f, DW = 2.2f;
    const string MatDir = "Assets/Materials/Gen";
    const string FloorDir = "Assets/Textures/Floor";
    const string WallDir = "Assets/Textures/Wall";
    const string WoodDir = "Assets/Textures/Wood";
    static readonly Color wallC = new Color(0.22f, 0.20f, 0.18f), wallT = new Color(0.5f, 0.47f, 0.43f);
    static readonly Color floorC = new Color(0.18f, 0.12f, 0.09f), floorT = new Color(0.6f, 0.55f, 0.5f);

    static System.Random rnd;
    static Dictionary<string, Material> cache;
    static Material woodM, trimM, doorM, clothM, sheetM, rugM, blackM, stainM, glassM, glowM, stepM;

    static readonly Vector3[] lamps = {
        new Vector3(-7.7f,0,-10), new Vector3(7.7f,0,-5), new Vector3(-19.7f,0,-7), new Vector3(19.7f,0,-7),
        new Vector3(-19.7f,0,8), new Vector3(19.7f,0,8), new Vector3(-5.7f,0,11),
        new Vector3(-5f,5,-13.7f), new Vector3(-19.7f,5,-8), new Vector3(19.7f,5,-8),
        new Vector3(-19.7f,5,8), new Vector3(19.7f,5,8), new Vector3(5.7f,5,11),
        new Vector3(-5.7f,-5,-10), new Vector3(-5.7f,-5,10), new Vector3(-19.7f,-5,-8),
        new Vector3(-19.7f,-5,8), new Vector3(19.7f,-5,-8), new Vector3(19.7f,-5,8),
        new Vector3(-19.7f,10,0), new Vector3(19.7f,10,0), new Vector3(0,10,13.7f)
    };

    // ======================= MENU =======================
    [MenuItem("Tools/Haunted Duo/Build Mansion")]
    static void Build()
    {
        var old = GameObject.Find("Mansion"); if (old != null) Object.DestroyImmediate(old);
        var old1 = GameObject.Find("Level1_Blockout"); if (old1 != null) Object.DestroyImmediate(old1);
        rnd = new System.Random(11);
        cache = new Dictionary<string, Material>();
        Folder("Assets/Materials"); Folder(MatDir);
        Folder("Assets/Textures"); Folder(FloorDir); Folder(WallDir); Folder(WoodDir);
        MakeMaterials();

        var root = new GameObject("Mansion");
        Undo.RegisterCreatedObjectUndo(root, "Build Mansion");
        var gB = Group(root, "Floor_B"); var gG = Group(root, "Floor_G"); var g1 = Group(root, "Floor_1");
        var gA = Group(root, "Floor_A"); var gR = Group(root, "Roof");

        BuildBasement(gB); BuildGround(gG); BuildFirst(g1); BuildAttic(gA);
        Slab(gR, "Roof", 15, -20, 20, -14, 14);
        BuildZones(root); BuildSpawns(root); Environment();

        SetView(4);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Mansion built. Use Tools > Haunted Duo > View menu items to peek inside.");
    }

    [MenuItem("Tools/Haunted Duo/View - All floors (use before Play)")] static void V4() { SetView(4); }
    [MenuItem("Tools/Haunted Duo/View - Hide Roof")] static void V3() { SetView(3); }
    [MenuItem("Tools/Haunted Duo/View - Up to First floor")] static void V2() { SetView(2); }
    [MenuItem("Tools/Haunted Duo/View - Up to Ground floor")] static void V1() { SetView(1); }
    [MenuItem("Tools/Haunted Duo/View - Basement only")] static void V0() { SetView(0); }

    static void SetView(int n)
    {
        var root = GameObject.Find("Mansion"); if (root == null) return;
        string[] names = { "Floor_B", "Floor_G", "Floor_1", "Floor_A", "Roof" };
        for (int i = 0; i < names.Length; i++)
        {
            var t = root.transform.Find(names[i]);
            if (t != null) t.gameObject.SetActive(i <= n);
        }
    }

    // ======================= FLOORS =======================
    static void BuildBasement(GameObject g)
    {
        const float yb = -5f;
        Slab(g, "Slab_B", yb, -20, 20, -14, 14);
        Outer(g, yb, false);
        Wall(g, "B_x-6", yb, -6, -14, 14, false, "PhaseWall", -8, DW, 8, DW);
        Wall(g, "B_x6", yb, 6, -14, 14, false, "PhaseWall", -8, DW, 8, DW);
        Wall(g, "B_zL", yb, -2, -20, -6, true, "PhaseWall", -13, DW);
        Wall(g, "B_zR", yb, -2, 6, 20, true, "PhaseWall", 13, DW);
        StairsDown(g, "Stairs_Down", -4, 7, 0, yb);
        Lamps(g, yb);

        Cyl(g, "Boiler", woodM, new Vector3(-14, yb + 1.6f, -8), new Vector3(3, 1.6f, 3), default(Vector3), true);
        Pipe(g, "Pipe_1", new Vector3(-19, yb + 4.2f, -8), new Vector3(-6, yb + 4.2f, -8), 0.35f);
        Pipe(g, "Pipe_2", new Vector3(-19, yb + 4.0f, -13), new Vector3(-19, yb + 4.0f, -3), 0.3f);
        P(g, "Crate_1", woodM, -17, yb, 6, 1.2f, 1.2f, 1.2f);
        P(g, "Crate_2", woodM, -15.8f, yb, 6, 1.2f, 1.2f, 1.2f);
        Q(g, "Crate_3", woodM, new Vector3(-16.4f, yb + 1.8f, 6), new Vector3(1.2f, 1.2f, 1.2f), new Vector3(0, 20, 0), true);
        Barrel(g, "Barrel_1", -19, yb, 12.3f); Barrel(g, "Barrel_2", -18, yb, 12.8f);
        P(g, "Shelf_Storage", trimM, -12, yb, 13.4f, 6, 2.4f, 0.6f);
        P(g, "Cell_Bench", woodM, 18, yb, -12, 2, 0.5f, 0.8f);
        for (int i = 0; i < 4; i++)
            Deco(g, "Chain_" + i, new Vector3(i < 2 ? 10 + i * 0.6f : 16 + (i - 2) * 0.6f, yb + 3.7f, i < 2 ? -6 : -9), new Vector3(0.05f, 2, 0.05f), blackM);
        P(g, "Wine_Rack_1", trimM, 19.3f, yb, 6, 0.8f, 2.2f, 8);
        P(g, "Wine_Rack_2", trimM, 12, yb, 13.35f, 6, 2.2f, 0.8f);
        Barrel(g, "Barrel_3", 14, yb, 4); Barrel(g, "Barrel_4", 15, yb, 4.8f);
        Barrel(g, "Barrel_5", 0, yb, -12); Barrel(g, "Barrel_6", 1, yb, -12.8f);
        Deco(g, "Stain", new Vector3(3, yb + 0.02f, -6), new Vector3(2, 0.02f, 2), stainM);
        P(g, "Crate_Pile", woodM, -1, yb, 10, 1.2f, 1.2f, 1.2f);
        Debris(g, yb, 20);
    }

    static void BuildGround(GameObject g)
    {
        const float yb = 0f;
        SlabHole(g, "Slab_G", yb, -20, 20, -14, 14, -5, -3, 0, 7);
        Outer(g, yb, true);
        Interior(g, yb);
        StairsUp(g, "Stairs_Up", 4, 0, yb);
        RailsHole(g, "Rail_DownHole", yb, -5, -3, 0, 7, false);
        Lamps(g, yb);

        WinF(g, "Win_G_F1", -14, yb, false); WinF(g, "Win_G_F2", 14, yb, true);
        WinB(g, "Win_G_B1", -13, yb, true); WinB(g, "Win_G_B2", 13, yb, false);
        WinL(g, "Win_G_L", 8, yb, false); WinR(g, "Win_G_R", -8, yb, false);

        // Entrance hall
        Deco(g, "Rug", new Vector3(0, 0.02f, -8), new Vector3(8, 0.04f, 5), rugM);
        P(g, "Pillar_1", trimM, -5, yb, -5, 0.9f, H, 0.9f); P(g, "Pillar_2", trimM, 5, yb, -5, 0.9f, H, 0.9f);
        Q(g, "Table_Overturned", woodM, new Vector3(-4, 0.55f, -10), new Vector3(2.4f, 0.15f, 1.2f), new Vector3(0, 25, 80), true);
        Chair(g, "Chair_H1", -3.2f, yb, -4, 10, true); Chair(g, "Chair_H2", 2.5f, yb, -5, 60, false);
        // Library
        P(g, "Shelf_L1", trimM, -19.35f, yb, -8, 0.7f, 3.6f, 6);
        P(g, "Shelf_L2", trimM, -17.5f, yb, -2.65f, 4, 3.6f, 0.7f);
        P(g, "Table_Reading", woodM, -13, yb, -8, 3, 0.9f, 1.4f);
        Chair(g, "Chair_L1", -13, yb, -6.6f, 180, false); Chair(g, "Chair_L2", -13, yb, -9.4f, 0, true);
        P(g, "Safe", blackM, -10, yb, -12.5f, 1, 1.2f, 1);
        // Kitchen
        P(g, "Counter", woodM, 17.5f, yb, -2.7f, 3.6f, 0.95f, 0.8f);
        P(g, "Stove", blackM, 11, yb, -2.7f, 1.2f, 1, 0.8f);
        P(g, "Table_Kitchen", woodM, 14, yb, -9, 3, 0.9f, 1.5f);
        Chair(g, "Chair_K1", 12, yb, -9, 80, true); Chair(g, "Chair_K2", 16.2f, yb, -9.5f, 200, false);
        // Dining
        P(g, "Table_Dining", woodM, -13, yb, 6, 8, 0.9f, 2.4f);
        Chair(g, "Chair_D1", -15, yb, 4, 0, false); Chair(g, "Chair_D2", -12, yb, 4, 0, true);
        Chair(g, "Chair_D3", -15, yb, 8.4f, 180, false); Chair(g, "Chair_D4", -11, yb, 8.4f, 170, false);
        P(g, "Cabinet", trimM, -19.35f, yb, 10, 0.7f, 2.2f, 3);
        // Study
        P(g, "Desk", woodM, 13, yb, 9, 3, 0.9f, 1.4f); Chair(g, "Chair_S1", 13, yb, 10.7f, 180, false);
        P(g, "Shelf_S", trimM, 19.35f, yb, 4, 0.7f, 3.6f, 6);
        // Stair hall
        P(g, "Clock", trimM, -5.6f, yb, 12, 0.6f, 2.4f, 0.5f);
        Debris(g, yb, 25);
    }

    static void BuildFirst(GameObject g)
    {
        const float yb = 5f;
        SlabHole(g, "Slab_1", yb, -20, 20, -14, 14, 3, 5, 0, 7);
        Outer(g, yb, false);
        Interior(g, yb);
        RailsHole(g, "Rail_UpHole", yb, 3, 5, 0, 7, true);
        StairsUp(g, "Stairs_ToAttic", -4, 0, yb);
        Lamps(g, yb);

        WinF(g, "Win_1_F1", -14, yb, false); WinF(g, "Win_1_F2", 0, yb, true); WinF(g, "Win_1_F3", 14, yb, false);
        WinB(g, "Win_1_B1", -13, yb, true); WinB(g, "Win_1_B2", 13, yb, false);
        WinL(g, "Win_1_L1", -8, yb, false); WinL(g, "Win_1_L2", 8, yb, false);
        WinR(g, "Win_1_R1", -8, yb, false); WinR(g, "Win_1_R2", 8, yb, false);

        P(g, "Bed_Kid_1", clothM, -18, yb, -12.2f, 1.2f, 0.6f, 2.4f);
        P(g, "Bed_Kid_2", clothM, -15, yb, -12.2f, 1.2f, 0.6f, 2.4f);
        P(g, "ToyBox", woodM, -12, yb, -4.5f, 1, 0.6f, 0.8f);
        Chair(g, "Chair_K_Fallen", -17, yb, -6, 40, true);
        P(g, "Bed_Master", clothM, 0, yb, -11.5f, 3, 0.7f, 4);
        P(g, "Wardrobe_M", trimM, -7.35f, yb, -12, 0.9f, 3, 2.4f);
        P(g, "Dresser_M", trimM, 7.35f, yb, -12, 0.9f, 1.1f, 2.4f);
        P(g, "Crib", woodM, 14, yb, -12, 1.4f, 0.9f, 1);
        P(g, "Shelf_N", trimM, 19.35f, yb, -8, 0.7f, 2.4f, 5);
        P(g, "Bed_Guest", clothM, -17, yb, 10, 2, 0.7f, 3);
        P(g, "Wardrobe_G", trimM, -19.35f, yb, 3, 0.9f, 3, 2.4f);
        P(g, "Clock_1", trimM, -5.6f, yb, 12, 0.6f, 2.4f, 0.5f);
        P(g, "Table_Landing", woodM, 0, yb, 11, 1.6f, 0.8f, 0.8f);
        P(g, "Shelf_Gallery", trimM, 19.35f, yb, 4, 0.7f, 3.6f, 6);
        P(g, "Desk_Gallery", woodM, 13, yb, 9, 3, 0.9f, 1.4f);
        Debris(g, yb, 25);
    }

    static void BuildAttic(GameObject g)
    {
        const float yb = 10f;
        SlabHole(g, "Slab_A", yb, -20, 20, -14, 14, -5, -3, 0, 7);
        Outer(g, yb, false);
        RailsHole(g, "Rail_AtticHole", yb, -5, -3, 0, 7, true);
        Lamps(g, yb);
        WinL(g, "Win_A_L", 0, yb, true); WinR(g, "Win_A_R", 0, yb, true);
        WinF(g, "Win_A_F", 0, yb, false); WinB(g, "Win_A_B", 0, yb, false);

        for (int z = -8; z <= 8; z += 8)
            Deco(g, "Beam_" + z, new Vector3(0, yb + 4.45f, z), new Vector3(39, 0.3f, 0.4f), trimM);
        P(g, "Pillar_A1", trimM, -12, yb, 0, 0.6f, H, 0.6f); P(g, "Pillar_A2", trimM, 12, yb, 0, 0.6f, H, 0.6f);
        P(g, "Trunk_1", woodM, -16, yb, -10, 1.4f, 0.8f, 0.8f); P(g, "Trunk_2", woodM, -14.4f, yb, -10, 1.2f, 0.7f, 0.8f);
        P(g, "Sheet_1", sheetM, -8, yb, -4, 2, 1.6f, 1.2f);
        P(g, "Sheet_2", sheetM, 12, yb, 6, 2.4f, 1.4f, 1.4f);
        P(g, "Sheet_3", sheetM, 15, yb, -8, 1.6f, 1.2f, 1.2f);
        P(g, "Crate_A1", woodM, 16, yb, 10, 1.2f, 1.2f, 1.2f); P(g, "Crate_A2", woodM, 17.2f, yb, 10, 1.2f, 1.2f, 1.2f);
        Debris(g, yb, 25);
    }

    // ======================= STRUCTURE =======================
    static void Outer(GameObject g, float yb, bool door)
    {
        Wall(g, "Out_Back", yb, 14, -20, 20, true, "Ground");
        Wall(g, "Out_Left", yb, -20, -14, 14, false, "Ground");
        Wall(g, "Out_Right", yb, 20, -14, 14, false, "Ground");
        if (door)
        {
            Wall(g, "Out_Front", yb, -14, -20, 20, true, "Ground", 0, 3f);
            Box(g, "Exit_Door", new Vector3(0, yb + DH / 2f, -14), new Vector3(2.6f, DH, 0.2f), "Default", doorM);
        }
        else Wall(g, "Out_Front", yb, -14, -20, 20, true, "Ground");
    }

    static void Interior(GameObject g, float yb)
    {
        Wall(g, "I_z-2", yb, -2, -20, 20, true, "PhaseWall", -14, DW, 0, 3f, 14, DW);
        Wall(g, "I_x-8", yb, -8, -14, -2, false, "PhaseWall", -8, DW);
        Wall(g, "I_x8", yb, 8, -14, -2, false, "PhaseWall", -8, DW);
        Wall(g, "I_x-6", yb, -6, -2, 14, false, "PhaseWall", 6, DW);
        Wall(g, "I_x6", yb, 6, -2, 14, false, "PhaseWall", 6, DW);
    }

    static void Wall(GameObject p, string name, float yb, float fc, float a, float b, bool alongX, string layer, params float[] gaps)
    {
        var list = new List<Vector2>();
        for (int i = 0; i + 1 < gaps.Length; i += 2) list.Add(new Vector2(gaps[i], gaps[i + 1]));
        list.Sort((m, n) => m.x.CompareTo(n.x));
        float cur = a; int k = 0;
        foreach (var gp in list)
        {
            float g0 = gp.x - gp.y / 2f, g1 = gp.x + gp.y / 2f;
            Seg(p, name + "_" + k, yb, fc, cur, g0, H, 0f, alongX, layer);
            Seg(p, name + "_Lintel" + k, yb, fc, g0, g1, H - DH, DH, alongX, layer);
            Frame(p, name + "_PostA" + k, yb, fc, g0 + 0.12f, alongX, layer);
            Frame(p, name + "_PostB" + k, yb, fc, g1 - 0.12f, alongX, layer);
            cur = g1; k++;
        }
        Seg(p, name + "_" + k, yb, fc, cur, b, H, 0f, alongX, layer);
    }

    static void Seg(GameObject p, string name, float yb, float fc, float a, float b, float h, float yo, bool alongX, string layer)
    {
        float len = b - a; if (len < 0.05f) return;
        float c = (a + b) / 2f, cy = yb + yo + h / 2f;
        Vector3 pos = alongX ? new Vector3(c, cy, fc) : new Vector3(fc, cy, c);
        Vector3 sc = alongX ? new Vector3(len, h, T) : new Vector3(T, h, len);
        Box(p, name, pos, sc, layer, Surf("Wall", WallDir, wallC, wallT, len, h, 3f));
    }

    static void Frame(GameObject p, string name, float yb, float fc, float c, bool alongX, string layer)
    {
        float cy = yb + DH / 2f;
        Vector3 pos = alongX ? new Vector3(c, cy, fc) : new Vector3(fc, cy, c);
        Vector3 sc = alongX ? new Vector3(0.25f, DH, 0.5f) : new Vector3(0.5f, DH, 0.25f);
        Box(p, name, pos, sc, layer, trimM);
    }

    static void Slab(GameObject p, string name, float yTop, float x0, float x1, float z0, float z1)
    {
        float w = x1 - x0, d = z1 - z0;
        if (w < 0.05f || d < 0.05f) return;
        Box(p, name, new Vector3((x0 + x1) / 2f, yTop - T / 2f, (z0 + z1) / 2f), new Vector3(w, T, d), "Ground",
            Surf("Slab", FloorDir, floorC, floorT, w, d, 2.5f));
    }

    static void SlabHole(GameObject p, string name, float yTop, float x0, float x1, float z0, float z1, float hx0, float hx1, float hz0, float hz1)
    {
        Slab(p, name + "_L", yTop, x0, hx0, z0, z1);
        Slab(p, name + "_R", yTop, hx1, x1, z0, z1);
        Slab(p, name + "_F", yTop, hx0, hx1, z0, hz0);
        Slab(p, name + "_B", yTop, hx0, hx1, hz1, z1);
    }

    static void StairsUp(GameObject p, string name, float xc, float z0, float yb)
    {
        for (int i = 0; i < 20; i++)
        {
            float top = yb + (i + 1) * 0.25f, h = top - yb;
            Box(p, name + "_" + i, new Vector3(xc, yb + h / 2f, z0 + (i + 0.5f) * 0.35f), new Vector3(2, h, 0.35f), "Ground", stepM);
        }
    }

    static void StairsDown(GameObject p, string name, float xc, float zTop, float yTop, float yBot)
    {
        for (int i = 0; i < 20; i++)
        {
            float top = yTop - (i + 1) * 0.25f, h = top - yBot;
            if (h < 0.05f) continue;
            Box(p, name + "_" + i, new Vector3(xc, yBot + h / 2f, zTop - (i + 0.5f) * 0.35f), new Vector3(2, h, 0.35f), "Ground", stepM);
        }
    }

    static void RailsHole(GameObject p, string name, float yb, float hx0, float hx1, float hz0, float hz1, bool front)
    {
        float cz = (hz0 + hz1) / 2f, lz = hz1 - hz0, cx = (hx0 + hx1) / 2f;
        Box(p, name + "_L", new Vector3(hx0 - 0.08f, yb + 0.55f, cz), new Vector3(0.1f, 1.1f, lz), "Default", trimM);
        Box(p, name + "_R", new Vector3(hx1 + 0.08f, yb + 0.55f, cz), new Vector3(0.1f, 1.1f, lz), "Default", trimM);
        if (front) Box(p, name + "_F", new Vector3(cx, yb + 0.55f, hz0 - 0.08f), new Vector3(hx1 - hx0 + 0.3f, 1.1f, 0.1f), "Default", trimM);
    }

    // ======================= WINDOWS AND LIGHTS =======================
    static void WinF(GameObject g, string n, float x, float yb, bool moon) { Window(g, n, new Vector3(x, yb + 2.8f, -13.82f), true, Vector3.forward, moon); }
    static void WinB(GameObject g, string n, float x, float yb, bool moon) { Window(g, n, new Vector3(x, yb + 2.8f, 13.82f), true, Vector3.back, moon); }
    static void WinL(GameObject g, string n, float z, float yb, bool moon) { Window(g, n, new Vector3(-19.82f, yb + 2.8f, z), false, Vector3.right, moon); }
    static void WinR(GameObject g, string n, float z, float yb, bool moon) { Window(g, n, new Vector3(19.82f, yb + 2.8f, z), false, Vector3.left, moon); }

    static Vector3 Sz(bool alongX, float len, float h, float th) { return alongX ? new Vector3(len, h, th) : new Vector3(th, h, len); }

    static void Window(GameObject p, string name, Vector3 c, bool alongX, Vector3 inward, bool moon)
    {
        float w = 2.4f, h = 2.2f;
        Vector3 ax = alongX ? Vector3.right : Vector3.forward;
        Deco(p, name + "_Glass", c, Sz(alongX, w, h, 0.06f), glassM);
        Deco(p, name + "_BarH", c, Sz(alongX, w, 0.08f, 0.12f), trimM);
        Deco(p, name + "_BarV", c, Sz(alongX, 0.08f, h, 0.12f), trimM);
        Deco(p, name + "_T", c + Vector3.up * (h / 2f), Sz(alongX, w + 0.3f, 0.14f, 0.18f), trimM);
        Deco(p, name + "_B", c - Vector3.up * (h / 2f), Sz(alongX, w + 0.3f, 0.14f, 0.18f), trimM);
        Deco(p, name + "_L", c - ax * (w / 2f), Sz(alongX, 0.14f, h, 0.18f), trimM);
        Deco(p, name + "_R", c + ax * (w / 2f), Sz(alongX, 0.14f, h, 0.18f), trimM);
        if (moon) Moon(p, name + "_Moon", c + inward * 0.6f, c + inward * 7f + Vector3.down * 2.2f);
    }

    static void Moon(GameObject p, string name, Vector3 pos, Vector3 target)
    {
        var go = new GameObject(name);
        go.transform.SetParent(p.transform, false);
        go.transform.localPosition = pos;
        go.transform.rotation = Quaternion.LookRotation((target - pos).normalized);
        var l = go.AddComponent<Light>();
        l.type = LightType.Spot; l.color = new Color(0.45f, 0.6f, 1f);
        l.intensity = 8f; l.range = 22f; l.spotAngle = 70f; l.innerSpotAngle = 30f; l.shadows = LightShadows.None;
    }

    static void Lamps(GameObject p, float yb)
    {
        int i = 0;
        foreach (var v in lamps)
        {
            if (!Mathf.Approximately(v.y, yb)) continue;
            Lamp(p, "Lamp_" + (i++), new Vector3(v.x, yb + 2.4f, v.z));
        }
    }

    static void Lamp(GameObject p, string name, Vector3 pos)
    {
        Deco(p, name + "_Body", pos, new Vector3(0.22f, 0.38f, 0.22f), glowM);
        var go = new GameObject(name + "_Light");
        go.transform.SetParent(p.transform, false);
        go.transform.localPosition = pos;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point; l.color = new Color(1f, 0.62f, 0.3f);
        l.intensity = 2.5f; l.range = 8f; l.shadows = LightShadows.None;
        var t = System.Type.GetType("LightFlicker, Assembly-CSharp");
        if (t != null) go.AddComponent(t);
    }

    // ======================= ZONES AND SPAWNS =======================
    static void BuildZones(GameObject root)
    {
        var z = Group(root, "Zones");
        Zone(z, "Zone_G_Library", 0, -20, -8, -14, -2); Zone(z, "Zone_G_EntranceHall", 0, -8, 8, -14, -2);
        Zone(z, "Zone_G_Kitchen", 0, 8, 20, -14, -2); Zone(z, "Zone_G_Dining", 0, -20, -6, -2, 14);
        Zone(z, "Zone_G_StairHall", 0, -6, 6, -2, 14); Zone(z, "Zone_G_Study", 0, 6, 20, -2, 14);
        Zone(z, "Zone_1_KidsRoom", 5, -20, -8, -14, -2); Zone(z, "Zone_1_MasterBedroom", 5, -8, 8, -14, -2);
        Zone(z, "Zone_1_Nursery", 5, 8, 20, -14, -2); Zone(z, "Zone_1_GuestRoom", 5, -20, -6, -2, 14);
        Zone(z, "Zone_1_Landing", 5, -6, 6, -2, 14); Zone(z, "Zone_1_Gallery", 5, 6, 20, -2, 14);
        Zone(z, "Zone_A_Attic", 10, -20, 20, -14, 14);
        Zone(z, "Zone_B_CellarHall", -5, -6, 6, -14, 14); Zone(z, "Zone_B_Boiler", -5, -20, -6, -14, -2);
        Zone(z, "Zone_B_Storage", -5, -20, -6, -2, 14); Zone(z, "Zone_B_Cells", -5, 6, 20, -14, -2);
        Zone(z, "Zone_B_WineCellar", -5, 6, 20, -2, 14);
    }

    static void Zone(GameObject p, string name, float yb, float x0, float x1, float z0, float z1)
    {
        var go = new GameObject(name);
        go.transform.SetParent(p.transform, false);
        go.transform.localPosition = new Vector3((x0 + x1) / 2f, yb + 2.35f, (z0 + z1) / 2f);
        var c = go.AddComponent<BoxCollider>();
        c.isTrigger = true;
        c.size = new Vector3(x1 - x0 - 0.6f, 4.4f, z1 - z0 - 0.6f);
    }

    static void BuildSpawns(GameObject root)
    {
        var s = Group(root, "Spawns");
        var h = new GameObject("Human_Spawn"); h.transform.SetParent(s.transform, false); h.transform.localPosition = new Vector3(-2, 1.1f, -10);
        var gh = new GameObject("Ghost_Spawn"); gh.transform.SetParent(s.transform, false); gh.transform.localPosition = new Vector3(2, 1.1f, -10);
    }

    static void Environment()
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.03f, 0.035f, 0.05f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.04f, 0.05f, 0.07f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.03f;
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) l.enabled = false;
    }

    // ======================= PROPS =======================
    static void Debris(GameObject p, float yb, int count)
    {
        for (int i = 0; i < count; i++)
            Box(p, "Plank_" + i, new Vector3(Rf(-18, 18), yb + 0.04f, Rf(-12, 12)), new Vector3(Rf(0.8f, 2.4f), 0.05f, Rf(0.12f, 0.3f)),
                "Default", woodM, new Vector3(Rf(0, 6), Rf(0, 180), Rf(0, 5)), false);
    }

    static void P(GameObject p, string name, Material m, float x, float yb, float z, float sx, float sy, float sz)
    {
        Box(p, name, new Vector3(x, yb + sy / 2f, z), new Vector3(sx, sy, sz), "Default", m);
    }

    static void Q(GameObject p, string name, Material m, Vector3 pos, Vector3 sc, Vector3 euler, bool col)
    {
        Box(p, name, pos, sc, "Default", m, euler, col);
    }

    static void Deco(GameObject p, string name, Vector3 pos, Vector3 sc, Material m)
    {
        Box(p, name, pos, sc, "Default", m, default(Vector3), false);
    }

    static void Barrel(GameObject p, string name, float x, float yb, float z)
    {
        Cyl(p, name, woodM, new Vector3(x, yb + 0.6f, z), new Vector3(0.8f, 0.6f, 0.8f), default(Vector3), true);
    }

    static void Pipe(GameObject p, string name, Vector3 a, Vector3 b, float d)
    {
        bool alongX = Mathf.Abs(a.x - b.x) > Mathf.Abs(a.z - b.z);
        float len = Vector3.Distance(a, b);
        Cyl(p, name, blackM, (a + b) / 2f, new Vector3(d, len / 2f, d), alongX ? new Vector3(0, 0, 90) : new Vector3(90, 0, 0), false);
    }

    static void Chair(GameObject p, string name, float x, float yb, float z, float yaw, bool fallen)
    {
        var r = new GameObject(name);
        r.transform.SetParent(p.transform, false);
        r.transform.localPosition = new Vector3(x, yb + (fallen ? 0.3f : 0f), z);
        r.transform.localRotation = Quaternion.Euler(0, yaw, fallen ? 90f : 0f);
        Part(r, "Seat", new Vector3(0, 0.45f, 0), new Vector3(0.6f, 0.08f, 0.6f));
        Part(r, "Back", new Vector3(0, 0.9f, -0.26f), new Vector3(0.6f, 0.9f, 0.08f));
        float[] o = { -0.25f, 0.25f };
        foreach (var a in o) foreach (var c in o) Part(r, "Leg", new Vector3(a, 0.2f, c), new Vector3(0.06f, 0.4f, 0.06f));
    }

    static void Part(GameObject r, string n, Vector3 lp, Vector3 sc)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = n;
        go.transform.SetParent(r.transform, false);
        go.transform.localPosition = lp;
        go.transform.localScale = sc;
        go.GetComponent<Renderer>().sharedMaterial = woodM;
    }

    // ======================= PRIMITIVES =======================
    static float Rf(float a, float b) { return (float)(a + rnd.NextDouble() * (b - a)); }

    static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int i = path.LastIndexOf('/');
        AssetDatabase.CreateFolder(path.Substring(0, i), path.Substring(i + 1));
    }

    static GameObject Group(GameObject parent, string name)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent.transform, false);
        return g;
    }

    static GameObject Box(GameObject parent, string name, Vector3 pos, Vector3 scale, string layer, Material mat, Vector3 euler = default(Vector3), bool collider = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(euler);
        go.transform.localScale = scale;
        int l = LayerMask.NameToLayer(layer);
        if (l >= 0) go.layer = l;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) { var c = go.GetComponent<Collider>(); if (c != null) Object.DestroyImmediate(c); }
        return go;
    }

    static GameObject Cyl(GameObject parent, string name, Material mat, Vector3 pos, Vector3 scale, Vector3 euler, bool collider)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(euler);
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) { var c = go.GetComponent<Collider>(); if (c != null) Object.DestroyImmediate(c); }
        return go;
    }

    // ======================= MATERIALS =======================
    static void MakeMaterials()
    {
        woodM = TexMat("Prop", WoodDir, new Color(0.17f, 0.11f, 0.07f), new Color(0.55f, 0.5f, 0.45f), Vector2.one);
        trimM = TexMat("Trim", WoodDir, new Color(0.14f, 0.09f, 0.06f), new Color(0.45f, 0.4f, 0.36f), new Vector2(1, 2));
        doorM = TexMat("Door", WoodDir, new Color(0.20f, 0.11f, 0.06f), new Color(0.6f, 0.5f, 0.42f), new Vector2(1, 1.5f));
        stepM = TexMat("Step", FloorDir, new Color(0.15f, 0.10f, 0.07f), new Color(0.5f, 0.45f, 0.4f), new Vector2(1, 0.3f));
        clothM = TexMat("Cloth", null, new Color(0.18f, 0.20f, 0.25f), Color.white, Vector2.one);
        sheetM = TexMat("Sheet", null, new Color(0.55f, 0.55f, 0.50f), Color.white, Vector2.one);
        rugM = TexMat("Rug", null, new Color(0.25f, 0.04f, 0.05f), Color.white, Vector2.one);
        blackM = TexMat("Black", null, new Color(0.01f, 0.01f, 0.015f), Color.white, Vector2.one);
        stainM = TexMat("Stain", null, new Color(0.18f, 0.01f, 0.01f), Color.white, Vector2.one);
        glassM = Emit("Glass", new Color(0.02f, 0.03f, 0.06f), new Color(0.15f, 0.35f, 0.9f) * 1.3f);
        glowM = Emit("Lantern", new Color(0.3f, 0.2f, 0.1f), new Color(1f, 0.6f, 0.25f) * 2f);
    }

    static Material Surf(string kind, string folder, Color fb, Color tint, float w, float h, float div)
    {
        string key = kind + "_" + Mathf.RoundToInt(w * 2) + "x" + Mathf.RoundToInt(h * 2);
        return TexMat(key, folder, fb, tint, new Vector2(Mathf.Max(0.2f, w / div), Mathf.Max(0.2f, h / div)));
    }

    static Texture2D FindTex(string folder, string word)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return null;
        foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            var n = System.IO.Path.GetFileNameWithoutExtension(path).ToLower();
            if (n.Contains(word)) return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        return null;
    }

    static void NormalImport(Texture2D t)
    {
        var imp = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) as TextureImporter;
        if (imp != null && imp.textureType != TextureImporterType.NormalMap)
        {
            imp.textureType = TextureImporterType.NormalMap;
            imp.SaveAndReimport();
        }
    }

    static Material NewMat(string key)
    {
        string path = MatDir + "/M_" + key + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        return m;
    }

    static Material TexMat(string key, string folder, Color fallback, Color tint, Vector2 tiling)
    {
        if (cache.ContainsKey(key)) return cache[key];
        var m = NewMat(key);
        Texture2D col = folder != null ? FindTex(folder, "color") : null;
        Texture2D nor = null;
        if (folder != null) { nor = FindTex(folder, "normalgl"); if (nor == null) nor = FindTex(folder, "normal"); }
        Color c = col != null ? tint : fallback;
        m.SetColor("_BaseColor", c); m.SetColor("_Color", c);
        if (col != null)
        {
            m.SetTexture("_BaseMap", col); m.SetTextureScale("_BaseMap", tiling);
            m.SetTexture("_MainTex", col); m.SetTextureScale("_MainTex", tiling);
        }
        if (nor != null)
        {
            NormalImport(nor);
            m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_BumpMap", nor); m.SetTextureScale("_BumpMap", tiling);
        }
        m.SetFloat("_Smoothness", 0.15f); m.SetFloat("_Glossiness", 0.15f);
        EditorUtility.SetDirty(m);
        cache[key] = m;
        return m;
    }

    static Material Emit(string key, Color baseC, Color emission)
    {
        if (cache.ContainsKey(key)) return cache[key];
        var m = NewMat(key);
        m.SetColor("_BaseColor", baseC); m.SetColor("_Color", baseC);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", emission);
        EditorUtility.SetDirty(m);
        cache[key] = m;
        return m;
    }
}