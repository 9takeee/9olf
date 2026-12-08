using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Cinemachine;


public class CameraOrbit : MonoBehaviour
{
    CinemachineVirtualCamera vcam;
    CinemachineOrbitalTransposer orbital;
    void Start()
    {
        vcam = GetComponent<CinemachineVirtualCamera>();
        orbital = vcam.GetCinemachineComponent<CinemachineOrbitalTransposer>();
    }


    void Update()
    {

        if (Input.GetMouseButton(1) == true)
        {
            orbital.m_XAxis.m_InputAxisValue = Input.GetAxis("Mouse X");
        }
        else
        {
            orbital.m_XAxis.m_InputAxisValue = 0f;
        }

    }
}
