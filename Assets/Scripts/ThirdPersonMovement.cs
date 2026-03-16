using UnityEngine;

public class ThirdPersonMovement : MonoBehaviour
{
    Animator Anim;
    public CharacterController controller;
    public Transform cam;

    public float speed = 6f;

    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;

     void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Anim = gameObject.GetComponent<Animator>();

        turnSmoothVelocity = 0;

    }




    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            Anim.SetBool("Run", true);
            Anim.SetBool("Idle", false);
            Anim.SetBool("Punch", false);
            Anim.SetBool("Kick", false);

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;

            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);

            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

        if (direction.magnitude <= 0.1f)
        {
            Anim.SetBool("Run", false);
            Anim.SetBool("Idle", true);

        }

        if (Input.GetMouseButtonDown(0))
        {
            Anim.SetBool("Punch", true);
            Anim.SetBool("Run", false);
            Anim.SetBool("Idle", false);

        }

        if (Input.GetMouseButtonDown(1))
        {
            Anim.SetBool("Kick", true);
            Anim.SetBool("Punch", false);
            Anim.SetBool("Run", false);
            Anim.SetBool("Idle", false);
        }


    }
}
