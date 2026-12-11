using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BallTest : MonoBehaviour
{
    int strokes = 0;
    [SerializeField, Range(1, 30)]int par = 5;
    [SerializeField, Range(-30f, 10f)]float obHeight = -5f;
    [SerializeField, Range(1f, 60f)] float power = 50f;
    [SerializeField, Range(4f, 20f)] float minDragDist = 5f;
    [SerializeField, Range(0.1f, 0.8f)] float maxScreenDragRatio = 0.6f;
    [SerializeField, Range(0.01f, 0.1f)] float stopSpeedThreshold = 0.07f;
    float aimRatio;
    bool isOB = false;
    bool isHoledIn = false;
    Vector3 lastPosition;
    Vector3 dragStart;
    Vector3 aimDir;
    Rigidbody rb;
    [SerializeField] TMP_Text strokeText;

    void Start()
    {
        Debug.Log("9olf start!");
        lastPosition = transform.position;
        rb = GetComponent<Rigidbody>();
        strokeText.text = strokes.ToString();

        if (transform.position.y < obHeight)
        {
            Debug.LogError("Ob Height 가 Ball 보다 높음");
        }

    }

    void Update()
    {
        //Debug.Log("속도: " + rb.velocity.magnitude);
        bool isStopped = rb.velocity.magnitude < stopSpeedThreshold;

        if (transform.position.y < obHeight)
        {
            if (isOB == false)
            {
                strokes = strokes + 1;
                strokeText.text = strokes.ToString();
                Debug.Log("OB! 현재 타수: " + strokes);
                transform.position = lastPosition;
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;

            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isHoledIn == true)
            {
                Debug.Log("이미 홀인함 (못 침)");
            }
            else if (isStopped == false)
            {
                Debug.Log("골프 안 해봤어? 공이 멈춰야 치는거야!");
            }
            else
            {
                Shoot(Vector3.forward, power);       // 테스트용: 월드 +Z 고정 (카메라 기준 아님, 일부러)
            }
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            dragStart = Input.mousePosition;
        }

        if (Input.GetMouseButton(0))
        {
            CalculateAim();
            Debug.Log(aimRatio);
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector3 drag = Input.mousePosition - dragStart;
            Vector3 shot = -drag;
            Vector3 camForward = Camera.main.transform.forward;
            camForward.y = 0f;
            if (camForward.magnitude < 0.01f)
            {
                camForward = Camera.main.transform.up;
                camForward.y = 0f;
            }
            camForward = camForward.normalized;
            Vector3 worldShot = Camera.main.transform.right * shot.x + camForward * shot.y;

            if (isHoledIn == true)
            {
                Debug.Log("이미 홀인함 (못 침)");
            }
            else if (isStopped == false)
            {
                Debug.Log("골프 안 해봤어? 공이 멈춰야 치는거야!");
            }
            else if (drag.magnitude < minDragDist)
            {
                Debug.Log("좀 더 당겨봐! ");
            }
            else
            {
                float maxDragPixels = Screen.height * maxScreenDragRatio;
                float dragRatio = Mathf.Clamp01(drag.magnitude / maxDragPixels);
                float dragPower = dragRatio * power;
                Shoot(worldShot.normalized, dragPower);
                Debug.Log("드래그: " + drag + " / 드래그 비율: " + dragRatio + " / 드래그 파워: " + dragPower + " / 샷: " + shot + " / 월드 샷: " + worldShot + " / 길이: " + drag.magnitude + " / 화면 높이: " + Screen.height + " / 이번 최대 거리: " + maxDragPixels);
            }
        }    
    }

    void Shoot(Vector3 direction, float shotPower)
    {
        lastPosition = transform.position;
        strokes = strokes + 1;
        strokeText.text = strokes.ToString();
        Debug.Log("팡! ⛳ 현재 타수: " + strokes);
        rb.AddForce(direction * shotPower, ForceMode.Impulse);
    }

    void CalculateAim()
    {
        Vector3 drag = Input.mousePosition - dragStart;
        Vector3 shot = -drag;
        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0f;
        if (camForward.magnitude < 0.01f)
        {
            camForward = Camera.main.transform.up;
            camForward.y = 0f;
        }
        camForward = camForward.normalized;
        Vector3 worldShot = Camera.main.transform.right * shot.x + camForward * shot.y;
        float maxDragPixels = Screen.height * maxScreenDragRatio;
        aimDir = worldShot.normalized;
        aimRatio = Mathf.Clamp01(drag.magnitude / maxDragPixels);
    }
    public void HoleIn()
    {
        if (isHoledIn == true)
        {
            Debug.Log("BallTest: 이미 홀인함(HoleIn 무시)");
            return;
        }
        isHoledIn = true;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        Debug.Log("BallTest: 홀인 받음!");
        if (strokes == 1)
        {
            Debug.Log("홀인원!!! ⛳");
        }
        else if (strokes == par - 2)
        {
            Debug.Log("이글!!");
        }
        else if (strokes == par - 1)
        {
            Debug.Log("버디!");
        }
        else if (strokes == par)
        {
            Debug.Log("파");
        }
        else if (strokes == par + 1)
        {
            Debug.Log("보기");
        }
        else
        {
            Debug.Log("더블 보기 이상... 😭");
        }
    }

}
