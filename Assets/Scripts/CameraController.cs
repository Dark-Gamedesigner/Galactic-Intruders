using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private float speed = 2f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start() => transform.position = new Vector3(player.position.x, player.position.y, transform.position.z);
    

    // Die Kamera neben dem Spielfeld Bewegen mit gleichbleibender Geschwindigkeit
    
    void LateUpdate(){
        transform.position += Vector3.up * speed * Time.deltaTime;
    }
}
