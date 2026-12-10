using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Cinemachine;


public class CameraOrbit : MonoBehaviour
{
    [SerializeField, Range(0f, 4f)] float minHeight = 1f;
    [SerializeField, Range(5f, 15f)] float maxHeight = 8f;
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
            orbital.m_FollowOffset.y = orbital.m_FollowOffset.y - Input.GetAxis("Mouse Y"); // 일부러 -로 반대
            orbital.m_FollowOffset.y = Mathf.Clamp(orbital.m_FollowOffset.y, minHeight, maxHeight);
        }
        else
        {
            orbital.m_XAxis.m_InputAxisValue = 0f;
        }
    }
}
