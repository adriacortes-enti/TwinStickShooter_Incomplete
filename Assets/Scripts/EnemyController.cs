using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    public float speed;
    public float speedChase;
    public float speedRotation;
    public float stoppingDistance;
    public Transform playerT;
    Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        Quaternion lookAt = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(playerT.position - transform.position), speedRotation * Time.deltaTime);
        transform.rotation = new Quaternion(0, lookAt.y, 0, lookAt.w);

        float dist = Vector3.Distance(transform.position, playerT.position);

        if (dist <= stoppingDistance) anim.SetFloat("Velocity", speed);
        else anim.SetFloat("Velocity", speedChase);

    }

    public void Kill()
    {
        Destroy(GetComponent<Rigidbody>());
        Destroy(anim);
        Destroy(GetComponent<CapsuleCollider>());

        gameObject.GetComponentInChildren<Rigidbody>()

        Destroy(this);
    }
}
