using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class HumanController : MonoBehaviour
{
    public Camera cam;
    public Light torch;
    public bool active = true;
    public float walkSpeed = 3.2f, runSpeed = 5.2f, lookSpeed = 2f, interactRange = 2.8f;
    [HideInInspector] public string prompt = "";

    CharacterController cc;
    float pitch, yVel, bob;
    int interactMask;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        interactMask = ~LayerMask.GetMask("Ghost", "GhostVision", "Human");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        prompt = "";
        if (!active || cam == null) return;

        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * lookSpeed, -80f, 80f);
        transform.Rotate(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

        float h = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
        float v = (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
        Vector3 dir = transform.right * h + transform.forward * v;
        if (dir.sqrMagnitude > 1f) dir.Normalize();
        bool run = Input.GetKey(KeyCode.LeftShift);
        float sp = run ? runSpeed : walkSpeed;

        if (cc.isGrounded && yVel < 0) yVel = -2f;
        yVel += -9.81f * Time.deltaTime;
        Vector3 vel = dir * sp; vel.y = yVel;
        cc.Move(vel * Time.deltaTime);

        bool moving = dir.sqrMagnitude > 0.01f;
        if (moving) bob += Time.deltaTime * (run ? 11f : 8f);
        cam.transform.localPosition = new Vector3(0, 1.6f + (moving ? Mathf.Sin(bob) * 0.035f : 0f), 0);

        if (Input.GetKeyDown(KeyCode.F) && torch != null) torch.enabled = !torch.enabled;

        Ray r = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(r, out hit, interactRange, interactMask, QueryTriggerInteraction.Ignore))
        {
            var it = hit.collider.GetComponentInParent<Interactable>();
            if (it != null && it.CanUse(false))
            {
                prompt = it.Prompt(false);
                if (Input.GetKeyDown(KeyCode.E)) it.Use(false);
            }
        }
    }
}