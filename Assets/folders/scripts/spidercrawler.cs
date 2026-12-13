
using UnityEngine;

public class SpiderCrawler : MonoBehaviour
{
    public Vector2 minXZ = new Vector2(-7, -13), maxXZ = new Vector2(7, -3);
    public float speed = 0.8f, fleeSpeed = 3.2f, fleeDistance = 3f;

    Transform[] legs = new Transform[8];
    float[] baseAngle = new float[8];
    Vector3 target;
    float pauseUntil;
    Transform human;

    void Start()
    {
        Build();
        var h = FindFirstObjectByType<HumanController>();
        if (h != null) human = h.transform;
        PickTarget();
    }

    void Build()
    {
        var sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        var mat = new Material(sh);
        mat.color = new Color(0.02f, 0.02f, 0.02f);

        Part(PrimitiveType.Sphere, new Vector3(0, 0.05f, 0), new Vector3(0.11f, 0.07f, 0.15f), mat);
        Part(PrimitiveType.Sphere, new Vector3(0, 0.05f, 0.1f), new Vector3(0.07f, 0.06f, 0.07f), mat);
        float[] ang = { 35, 65, 115, 145 };
        for (int i = 0; i < 8; i++)
        {
            float a = i < 4 ? ang[i] : -ang[i - 4];
            var pv = new GameObject("Leg" + i).transform;
            pv.SetParent(transform, false);
            pv.localPosition = new Vector3(0, 0.05f, 0);
            pv.localRotation = Quaternion.Euler(0, a, 0);
            var leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(leg.GetComponent<Collider>());
            leg.transform.SetParent(pv, false);
            leg.transform.localPosition = new Vector3(0, -0.01f, 0.1f);
            leg.transform.localScale = new Vector3(0.012f, 0.012f, 0.2f);
            leg.GetComponent<Renderer>().sharedMaterial = mat;
            legs[i] = pv; baseAngle[i] = a;
        }
    }

    void Part(PrimitiveType t, Vector3 pos, Vector3 sc, Material m)
    {
        var g = GameObject.CreatePrimitive(t);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(transform, false);
        g.transform.localPosition = pos; g.transform.localScale = sc;
        g.GetComponent<Renderer>().sharedMaterial = m;
    }

    Vector3 ClampArea(Vector3 p)
    {
        p.x = Mathf.Clamp(p.x, minXZ.x, maxXZ.x);
        p.z = Mathf.Clamp(p.z, minXZ.y, maxXZ.y);
        p.y = transform.position.y;
        return p;
    }

    void PickTarget()
    {
        target = new Vector3(Random.Range(minXZ.x, maxXZ.x), transform.position.y, Random.Range(minXZ.y, maxXZ.y));
    }

    void Animate(float amount)
    {
        for (int i = 0; i < 8; i++)
            legs[i].localRotation = Quaternion.Euler(0, baseAngle[i] + Mathf.Sin(Time.time * 14f + i * 0.9f) * 12f * amount, 0);
    }

    void Update()
    {
        bool flee = false;
        if (human != null)
        {
            Vector3 d = transform.position - human.position; d.y = 0;
            if (d.magnitude < fleeDistance) { flee = true; target = ClampArea(transform.position + d.normalized * 2f); }
        }
        if (!flee && Time.time < pauseUntil) { Animate(0.1f); return; }

        Vector3 to = target - transform.position; to.y = 0;
        if (to.magnitude < 0.1f)
        {
            pauseUntil = Time.time + Random.Range(0.5f, 2.5f);
            PickTarget();
            Animate(0.1f);
            return;
        }
        transform.position += to.normalized * (flee ? fleeSpeed : speed) * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to.normalized), 8f * Time.deltaTime);
        Animate(1f);
    }
}
