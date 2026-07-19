using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class RaumSchiffPlayer : Raumschiff
{
    //public Lasers lasers;
    private RaumSchiffPlayer Player;
    
    [SerializeField] private float Speed;
    [SerializeField] private float smoothness;
    
    [Header("Camera Bounds")]
    [SerializeField] private Transform cameraController;
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float minY = -8f;
    [SerializeField] private float maxY = 8f;
    
    public List<Lasers> Weapon;

    [SerializeField] private GameObject model;
    
    [SerializeField] private Transform LaserSpawner;

    private Vector3 currentVelocity;
    private Vector3 currentPos;

    // Im Update passiert die ständige Abfrage der Bewegung, das Abfragen ob ein Schuss passiert und das prüfen ob die Hülle kleiner oder 0 ist 
    private void Update(){
        Movement();
        
        if (Mouse.current.leftButton.wasPressedThisFrame){
            Shoot();
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame){
            Shoot();
        }
        
        if (hull <= 0){
            Destroy(gameObject);
        }
    }
    
    // Bewegung aus der Parent Klasse überschrieben
    public override void Movement(){
        
        
        var MousePos = Mouse.current.position.value;                                                    // Position gerade jetzt wird gespeichert 
        Ray MausStrahl = Camera.main.ScreenPointToRay(MousePos);                                            // Kamera richtet sich auf einen Point 
        Spielfeld.Raycast(MausStrahl, out float Distanz);                                                      // errechnet die Distanz auf dem Spielfeld
        Vector3 SollPos = MausStrahl.GetPoint(Distanz);                                                        // Der Mausstrahl visiert den Punkt an
        
        float stepThisFrame = (Speed * Time.deltaTime);                                                        // Schritt pro Frame in einer bestimmten Zeit 
        transform.position = Vector3.MoveTowards(transform.position, SollPos, stepThisFrame);     // Bewegen zum Punkt 
        
        // Dies sollte für die Bildschirmlinie sein damit ein Charakter nicht aus dem Bild fliegt
       /* var minPlayerPosX = cameraController.position.x + minX;
        var maxPlayerPosX = cameraController.position.x + maxX;
        var minPlayerPosY = cameraController.position.y + minY;
        var maxPlayerPosY = cameraController.position.y + maxY;
        currentPos.x = Mathf.Clamp(currentPos.x, minPlayerPosX, maxPlayerPosX);
        currentPos.y = Mathf.Clamp(currentPos.y, minPlayerPosY, maxPlayerPosY);*/
    }
        // TODO Schuss streuung
    public override void Shoot(){
        if (Mouse.current.leftButton.wasPressedThisFrame){                                                              // wenn links klick bei der Maus erfolgt
            //if (Weapon == null || Weapon.Count == 0 || LaserSpawner == null)return;
            GameObject laser = Instantiate(Weapon[0].Laser, LaserSpawner.position, LaserSpawner.rotation);              // wird ein Laser der in Laserspawner definiert ist erzeugt
            Collider colliderPlayer = laser.GetComponent<Collider>();                                                   // Wenn der Collider vom Spieler und Laser...
            Collider colliderLaser = GetComponent<Collider>();                                                          // ...übereinstimmen dann...
            if (colliderPlayer != null && colliderLaser != null){
                Physics.IgnoreCollision(colliderPlayer, colliderLaser);                                                 // ...Ignoriert die Collision des abfeuernden 
            }
            laser.GetComponent<Rigidbody>().AddForce(transform.up *100, ForceMode.Impulse);                             // Hiermit wird das Projektil mit AddForce in die Richtung gefeuert
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame){                                                        // siehe erstes if statement nur mit rechter Mausklick
            GameObject doubleLaser = Instantiate(Weapon[1].DoubleLaser, LaserSpawner.position, LaserSpawner.rotation);  // siehe oben nur mit einem dubleLaser
            Physics.IgnoreCollision(doubleLaser.GetComponent<Collider>(),GetComponent<Collider>());
        }
    }
}