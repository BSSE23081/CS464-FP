using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class GhostController : MonoBehaviour
{
    public Camera cam;
    public bool active = true;
    public float moveSpeed = 3.8f, lookSpeed = 2f, interactRange = 3f;
    public float maxEnergy = 100f, drain = 28f, regen = 14f;
    [HideInInspector] public float energy = 100f;
    [HideInInspector] public bool phasing;
    [HideInInspector] public string prompt = "";

    CharacterController cc;
    int wallMask, interactMask;
    float yVel, pitch;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        energy = maxEnergy;
        wallMask = LayerMask.GetMask("PhaseWall");
        interactMask = ~LayerMask.GetMask("Ghost", "Human");
        if (cam != null)
        {
            cam.transform.localPosition = new Vector3(0, 1.6f, 0);
            cam.transform.localRotation = Quaternion.identity;
            int gl = LayerMask.NameToLayer("Ghost");
            cam.cullingMask = gl >= 0 ? ~(1 << gl) : ~0;   // apna body nazar na aaye, orbs aayen
        }
    }

    public void ResetLook()
    {
        pitch = 0f;
        if (cam != null) cam.transform.localRotation = Quaternion.identity;
        yVel = 0f;
    }

    void Update()
    {
        prompt = "";
        if (cc == null) return;

        bool inside = Physics.CheckSphere(transform.position + Vector3.up * 0.9f, 0.3f, wallMask, QueryTriggerInteraction.Ignore);
        bool want = active && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && energy > 0.5f;
        phasing = want || inside;
        cc.excludeLayers = phasing ? wallMask : 0;

        if (want) energy = Mathf.Max(0f, energy - drain * Time.deltaTime);
        else if (!inside) energy = Mathf.Min(maxEnergy, energy + regen * Time.deltaTime);

        Vector3 dir = Vector3.zero;
        if (active)
        {
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * lookSpeed, -80f, 80f);
            transform.Rotate(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
            if (cam != null) cam.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

            float h = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
            float v = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
            dir = transform.right * h + transform.forward * v;
            if (dir.sqrMagnitude > 1f) dir.Normalize();
        }

        if (cc.isGrounded && yVel < 0) yVel = -2f;
        yVel += -9.81f * Time.deltaTime;
        Vector3 vel = dir * moveSpeed; vel.y = yVel;
        cc.Move(vel * Time.deltaTime);

        if (!active || cam == null) return;
        Ray r = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(r, out hit, interactRange, interactMask, QueryTriggerInteraction.Ignore))
        {
            var it = hit.collider.GetComponentInParent<Interactable>();
            if (it != null && it.CanUse(true))
            {
                prompt = it.Prompt(true);
                if (Input.GetKeyDown(KeyCode.E)) it.Use(true);
            }
        }
    }
}