using TMPro;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //player Referenz
    public GameObject player;

    //camera offset Vector
    private  Vector3 topOffset = new Vector3(0, 7, -8);
    private Vector3 driverOffset = new Vector3(0, 2, 1);
    private Vector3 offset = new Vector3(0, 7, -8);

    public bool cameraToggle = true;

    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {

        if (Input.GetKeyDown("space"))
        {
            if (cameraToggle)
            {
                //DriverView
                offset = driverOffset;
                cameraToggle = false;
            }
            else
            {
                //topView
                offset = topOffset;
                cameraToggle = true;
            }
        }
            //Camera Follow Player + Offset
            transform.position = player.transform.position + offset;
    }
}
