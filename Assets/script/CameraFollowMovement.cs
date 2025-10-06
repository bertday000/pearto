using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowMovement : MonoBehaviour
{
    
    [SerializeField] Transform Tank;
    [SerializeField] Vector3 distance;
    [SerializeField] float smoothspeed;

    void Start()
    {
        
    }

    
    void Update()
    {   

        Vector3 targetPos = Tank.position + distance;
        Vector3 smoothPos = Vector3.Lerp(transform.position, targetPos, smoothspeed * Time.deltaTime);

        transform.position = smoothPos;
    }
}
