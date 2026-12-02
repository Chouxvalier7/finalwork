using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace SurvivalGame
{
public class CameraFollow : MonoBehaviour
{

    public GameObject m_Target;

    public float m_SmoothSpeed;
    public Vector3 m_Offset;


    void LateUpdate()
    {
        Vector3 desiredPosition = m_Target.transform.position + m_Offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, m_SmoothSpeed*Time.deltaTime);
        transform.position = smoothedPosition;
    }
}
}