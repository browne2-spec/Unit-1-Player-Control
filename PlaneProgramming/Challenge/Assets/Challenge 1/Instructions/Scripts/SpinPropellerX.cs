using UnityEngine;
using UnityEngine.InputSystem;

public class SpinPropellerX : MonoBehaviour
{
    public float rotationSpeed = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public Vector2 moveInput;
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * rotationSpeed * moveInput.x);
    }

}
