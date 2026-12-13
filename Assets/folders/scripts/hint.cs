using UnityEngine;

public class GhostHint : MonoBehaviour
{
    public GameObject target;

    void Update()
    {
        if (target != null && !target.activeSelf && GameManager.I != null && GameManager.I.AllRelics())
            target.SetActive(true);
    }
}