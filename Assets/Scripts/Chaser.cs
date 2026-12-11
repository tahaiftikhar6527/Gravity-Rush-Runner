using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chaser : MonoBehaviour
{
    public Transform player;
    public float speed = 6.5f; 
    public float maxDistance = 5f;

    void Start()
    {

    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;

        float dist = player.position.x - transform.position.x;

        if(dist > maxDistance) {
           
            transform.position = new Vector3(player.position.x - maxDistance, transform.position.y, 0);
        }
    }
}
