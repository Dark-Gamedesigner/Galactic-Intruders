using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private float speed = 2f;
    
   
    // Die Kamera neben dem Spielfeld Bewegen mit gleichbleibender Geschwindigkeit
    void LateUpdate(){
        transform.position += Vector3.up * speed * Time.deltaTime;
    }
}
