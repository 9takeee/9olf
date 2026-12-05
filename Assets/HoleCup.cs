using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoleCup : MonoBehaviour
{

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") == true)
        {
            BallTest ball = other.GetComponent<BallTest>();
            ball.HoleIn();
            Debug.Log(name + " 감지! 들어온 놈: " + ball);
        }
    }
}
