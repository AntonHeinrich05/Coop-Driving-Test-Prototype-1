using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // private Variabes
    [SerializeField] private string inputID = "";

    private  float speed = 17.5f;
    private float turnSpeed = 50;
    private float horizontalInput;
    private float forwardInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // player Input
        horizontalInput = Input.GetAxis("Horizontal" + inputID);
        forwardInput = Input.GetAxis("Vertical" + inputID);

        //move Vehicle
        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput);

        // rotate Vehicle
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalInput);
    }
}
