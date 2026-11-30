using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float speedRotation;
    public Transform target;
    InputSystem_Actions input;
    public GameObject plyrCapsule;

    private void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();
    }
    void Update()
    {        
        //movement
        Vector3 mov = input.Player.Move.ReadValue<Vector2>();
        mov.z = mov.y;
        mov.y = 0;

        mov = transform.TransformDirection(mov);
        transform.position += mov * speed * Time.deltaTime;

        //look
        Quaternion lookAt = Quaternion.Slerp(plyrCapsule.transform.rotation, Quaternion.LookRotation(target.position - plyrCapsule.transform.position), speedRotation * Time.deltaTime);
        plyrCapsule.transform.rotation = new Quaternion(0, lookAt.y, 0, lookAt.w);
    }
}
