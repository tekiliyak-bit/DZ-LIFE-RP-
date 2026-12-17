using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BasicPlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 540f;
    public float gravity = -20f;
    private CharacterController controller;
    private float verticalVelocity;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(h, 0, v);
        input = Vector3.ClampMagnitude(input, 1f);

        if (input.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(input, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        Vector3 motion = transform.forward * (input.magnitude * moveSpeed);
        motion.y = verticalVelocity;
        controller.Move(motion * Time.deltaTime);
    }
}
