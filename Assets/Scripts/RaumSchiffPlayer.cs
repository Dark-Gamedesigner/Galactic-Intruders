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
    
    //public bool hit = false;
    //public LayerMask Player;
    //private float _shoot;

    private void Start(){
        //
    }

    private void Update(){
        //_shoot -= Time.deltaTime;
        Movement();
        //currentPos = Movement();
        if (Mouse.current.leftButton.wasPressedThisFrame){
            Shoot();
            
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame){
            Shoot();
        }
        
        if (hull <= 0){
            Destroy(gameObject);
        }
        
        //transform.position = Vector3.SmoothDamp(transform.position, currentPos, ref currentVelocity, smoothness);
    }
    
    // Bewegung aus der Parent Klasse überschrieben
    protected override void Movement(){
        
        
        var MousePos = Mouse.current.position.value;                                                    // Position gerade jetzt wird gespeichert 
        Ray MausStrahl = Camera.main.ScreenPointToRay(MousePos);                                            // Kamera richtet sich auf einen Point 
        Spielfeld.Raycast(MausStrahl, out float Distanz);                                                      // errechnet die Distanz auf dem Spielfeld
        Vector3 SollPos = MausStrahl.GetPoint(Distanz);                                                        // Der Mausstrahl visiert den Punkt an
        
        float stepThisFrame = (Speed * Time.deltaTime);                                                        // Schritt pro Frame in einer bestimmten Zeit 
       /* var minPlayerPosX = cameraController.position.x + minX;
        var maxPlayerPosX = cameraController.position.x + maxX;
        var minPlayerPosY = cameraController.position.y + minY;
        var maxPlayerPosY = cameraController.position.y + maxY;

        currentPos.x = Mathf.Clamp(currentPos.x, minPlayerPosX, maxPlayerPosX);
        currentPos.y = Mathf.Clamp(currentPos.y, minPlayerPosY, maxPlayerPosY);*/
        transform.position = Vector3.MoveTowards(transform.position, SollPos, stepThisFrame);   // Bewegen zum Punkt 
    }
        // TODO Schuss streuung
    protected override void Shoot(){

        if (Mouse.current.leftButton.wasPressedThisFrame){                                                              // wenn links klick bei der Maus erfolgt
            if (Weapon == null || Weapon.Count == 0 || LaserSpawner == null)return;
            GameObject laser = Instantiate(Weapon[0].Laser, LaserSpawner.position, LaserSpawner.rotation);              // wird ein Laser der in Laserspawner definiert ist erzeugt
            Collider colliderPlayer = GetComponent<Collider>();
            Collider colliderLaser = GetComponent<Collider>();
            if (colliderPlayer != null && colliderLaser != null){
                Physics.IgnoreCollision(colliderPlayer, colliderLaser);                                                 // Ignoriert die Collision des abfeuernden 
            }

            laser.GetComponent<Rigidbody>().AddForce(transform.up *100, ForceMode.Impulse);

            //Destroy(laser);

            /*var LaserPos = newLaser.transform.position;
            LaserPos.y = newLaser.transform.position.y;
            newLaser.transform.position = LaserPos;
            _shoot = 1 / Mathf.Max(-0.01f, 0.01f);

            if (Time.deltaTime < 1){

            }*/
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame){                                                        // siehe erstes if statement nur mit rechter Mausklick
            GameObject doubleLaser = Instantiate(Weapon[1].DoubleLaser, LaserSpawner.position, LaserSpawner.rotation);    // siehe oben nur mit einem dubleLaser
            Physics.IgnoreCollision(doubleLaser.GetComponent<Collider>(),GetComponent<Collider>());
            // Destroy(doubleLaser);
            
            
            /*var DoubleLaserPos = newDoubleLaser.transform.position;
            DoubleLaserPos.y = newDoubleLaser.transform.position.y;
            newDoubleLaser.transform.position = DoubleLaserPos;*/
        }
    }
}