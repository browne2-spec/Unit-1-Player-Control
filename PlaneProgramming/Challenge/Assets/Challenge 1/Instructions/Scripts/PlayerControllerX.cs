using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class PlayerControllerX : MonoBehaviour
{
    public float speed = 15f;
    public float rotationSpeed = 12f;
    public float verticalInput;

    public InputAction moveAction;

    public Vector2 moveInput;

    // Start is called before the first frame update
    void Start()
    {
        moveAction.Enable();
    }
    // Update is called once per frame
     void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector3>();
        // get the user's vertical input
        verticalInput = Input.GetAxis("vertical");

        // move the plane forward at a constant rate
        transform.Translate(Vector3.forward * Time.deltaTime * speed * Time.deltaTime);

        // tilt the plane up/down based on up/down arrow keys
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime * verticalInput);
    }
}
