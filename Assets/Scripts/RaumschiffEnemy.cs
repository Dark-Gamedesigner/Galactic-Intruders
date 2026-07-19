using System;
using System.Collections.Generic;
using NUnit.Framework.Internal.Filters;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;


public class RaumschiffEnemy: Raumschiff
{
    private float normalEnemy;
    
    [SerializeField] private float _speed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _coolDown;
    [SerializeField] private float _arrivalDistance;
    [SerializeField]private float Range;
    
    [SerializeField] private int _currentWaypointCount;
    [SerializeField] private int trackDestroyed;
    
    private Vector3 _targetDirection;
    
    private Rigidbody _rigidbody;
    
    [SerializeField] private Transform LaserSpawner;

    [SerializeField] private List<Transform> wayPoints;
    public List<Lasers> Weapon;
   

    private void Start(){
        if (wayPoints.Count <= 0){                                                  // Wenn Waypoint Count 0 ist dann...
            wayPoints = FindAnyObjectByType<EnemySpawner>().EnemyWayPoints;         // ... sucht es sich aus der Liste einen Waypoint 
            SetRandomWayPoint();                                                    // und setzt ihn 
        }
    }

    
    private void FixedUpdate(){
        ToWayPointMovement();                                                      // Stetige Bewegung zu den Waypoints 
        
        if (_coolDown > 0){                                                        // Wenn der Laser-Cooldown größer als 0 ...
            _coolDown -= Time.fixedDeltaTime;                                      // dann runter rechnen 
        }
        else{
            RaumSchiffPlayer target = AquireTarget();                              // andernfalls RaumschiffPlayer anvisieren
            if (target != null){                                                // wenn das Ziel nicht 0 ist ...
                LookAtTarget2D(target.transform.position);                         // ... dann das Ziel anschauen ...
                Shoot(target);                                                     // ... und Schuss
            }
        }
        
        // Prüfen ob Hülle kleiner gleich 0 ist dann den Gegner zerstören
        if (hull <= 0){
            Destroy(gameObject);
            
            // Wenn gegner Zerstört dann soll festgehalten werden wieviele zerstört wurden (wird später noch fertiggestellt)
            EnemyDestroyed.TrackGegnerDestroyed.Invoke();
            Debug.Log(EnemyDestroyed.TrackGegnerDestroyed);
        }
    }
    
    // Funktion für das Ansehen des Ziels
    private void LookAtTarget2D(Vector3 targetPos){
        Vector3 direct = targetPos - transform.position;
        direct.z = 0;
        if (direct != Vector3.zero){
            float angle = Mathf.Atan2(direct.y, direct.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }
    }
    
    // Funktion zum direkten Anzielen des Spielers
    private RaumSchiffPlayer AquireTarget(){
        var ColliderRange = Physics.OverlapSphere(transform.position, Range, LayerMask.GetMask("Player"));  // Wenn Collider in Reichweite...
        RaumSchiffPlayer targetCandidate = null;                                                                                    
        foreach (var collider in ColliderRange){
            if (collider.GetComponent<RaumSchiffPlayer>() != null){                                                             // Wenn die Collider etwas mit der Komponente RaumschiffPlayer gefunden haben
                targetCandidate = collider.GetComponent<RaumSchiffPlayer>();                                                       // und das Target die Komponente RaumschiffPlayer hat
                break;
            }
        }
        
        return targetCandidate;                                                                                                    //dann gibt es diesen als Rückgabewert für die weitere Verwendung
    }
    
    private void ToWayPointMovement(){
        Vector3 targetPos = wayPoints[_currentWaypointCount].position;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, _speed * Time.deltaTime);   // Gegner fliegt zum Waypoint 
        if (Vector3.Distance(transform.position, targetPos) <= _arrivalDistance){                                                // Wenn der Gegner am Waypoint angekommen ist 
            SetRandomWayPoint();                                                                                                // setze neuen Waypoint 
        }
    }
    
    // Funktion zum setzen der Waypoints
    private void SetRandomWayPoint(){
        _currentWaypointCount = Random.Range(0, wayPoints.Count);
    }
    
    // Schuss Funktion des Enemy
    private void Shoot(Raumschiff target){
        GameObject laser = Instantiate(Weapon[0].Laser, LaserSpawner.position, LaserSpawner.rotation);                  // Laser wird erschaffen
        Collider colliderEnemy = laser.GetComponent<Collider>();                                                        // Wenn der Collider vom Enemy und Laser...
        Collider colliderLaser = GetComponent<Collider>();                                                              // ...übereinstimmen dann...
        if (colliderEnemy != null && colliderLaser != null){
            Physics.IgnoreCollision(colliderEnemy, colliderLaser);                                                      // ...Ignoriert die Collision des abfeuernden 
        }
        laser.GetComponent<Rigidbody>().AddForce(laser.transform.up * 100,ForceMode.Impulse);                           // Hiermit wird das Projektil mit AddForce in die Richtung gefeuert
        
        _coolDown = 1 / Mathf.Max(fireRate, 0.002f);                                                                    // Cooldown-Berechnung des Lasers
    }
}