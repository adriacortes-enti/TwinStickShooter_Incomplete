using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public float knockbackForce = 10;
    InputSystem_Actions input;

    public LayerMask lookAtMask;
    public Vector3 lookingAt { get; private set; }
    public float maxDistance = 1000;

    private void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();
    }

    void Update()
    {
        RaycastHit hit;
        Debug.DrawRay(transform.position, transform.forward * maxDistance, Color.red);
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxDistance, lookAtMask))
        {
            Debug.DrawRay(transform.position, transform.forward * hit.distance, Color.green);
            lookingAt = hit.point;
        }
        else
        {
            lookingAt = transform.position + transform.forward * maxDistance;
        }

        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

        if (input.Player.Attack.WasPressedThisFrame())
        {
            line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1);
            line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1);

            line.SetPosition(0, transform.position);
            line.SetPosition(1, transform.position + transform.forward * 1000);

            hit.transform.gameObject.GetComponent<EnemyController>().Kill();
            hit.transform.gameObject.GetComponent<Rigidbody>().AddForce(transform.forward * 1000);
        }
    }
}
