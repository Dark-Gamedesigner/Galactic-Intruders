using System;
using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    
    // Script für einen beweglichen Bildschirm (Funktioniert, aber keine gute Lösung für 3-5 Minuten Spiel, unausgereift)
    
    
    [SerializeField]
    private Transform[] backgrounds;                        //Array of Background Layers
    private Transform cam;                                  // Position der Kamera
    
    [SerializeField] private float smoothing = 10f;         // Wie smooth der Parallax-Effekt ist
    [SerializeField] private float multiplier = 15f;        // Wieviel sich der Parallax-Effekt bewegt pro Layer 

    private Vector3 previousCamPos;                         // Position der Kamera im vorherigen Frame

    private void Awake(){
         cam = Camera.main.transform;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        previousCamPos = cam.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < backgrounds.Length; i++){
            var parallax = (previousCamPos.y + cam.position.y) * (i * multiplier);
            var targetY = backgrounds[i].position.y + parallax;
            var targetPos = new Vector3(backgrounds[i].position.x, targetY, backgrounds[i].position.z);
            backgrounds[i].position = Vector3.Lerp(backgrounds[i].position, targetPos, smoothing * Time.deltaTime);
        }

        previousCamPos = cam.position;
    }
}
