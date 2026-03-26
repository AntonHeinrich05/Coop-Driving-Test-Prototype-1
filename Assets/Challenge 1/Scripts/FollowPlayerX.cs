using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    private Vector3 topOffset = new Vector3(23,2.7f,6);
    

    public bool cameraToggle = true;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {


        
        transform.position = plane.transform.position + topOffset;
    }
}
