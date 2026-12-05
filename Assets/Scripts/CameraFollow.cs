using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float offset = 4f; 

   
    void Start()
    {

    }

    void LateUpdate()
    {
        float x = player.position.x+offset;
        transform.position = new Vector3(x, 0, -10); 

    }
}
