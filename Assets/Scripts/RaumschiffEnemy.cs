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
    //[SerializeField] private float _changeDirectionCoolDown;
    [SerializeField] private float _arrivalDistance;

    
    [SerializeField] private int _currentWaypointCount;
    
    private Vector3 _targetDirection;
    
    //private RaumschiffAwarness _raumschiffAwarness;
    
    private Rigidbody _rigidbody;
    [SerializeField] private int trackDestroyed;
    [SerializeField] private Transform LaserSpawner;

    [SerializeField]private float Range;
    //public LayerMask Enemy;
    
    //[SerializeField] private List<Transform> waypoints;
    [SerializeField] private List<Transform> wayPoints;
    public List<Lasers> Weapon;
    /*private RaumSchiffPlayer Target(){
        var collidersInRange = Physics.OverlapBox(transform.position,  , LayerMask.GetMask("RaumschiffPlayer"));
        RaumSchiffPlayer targetCandidate = null;
        foreach (var collider in collidersInRange){
            if (collider.GetComponent<RaumSchiffPlayer>() != null){
                targetCandidate = collider.GetComponent<RaumSchiffPlayer>();
                break;
            }
        }*/

    private void Start(){
        if (wayPoints.Count <= 0){                                                  // Wenn Waypoint Count 0 ist dann...
            wayPoints = FindAnyObjectByType<EnemySpawner>().EnemyWayPoints;         // ... sucht es sich aus der Liste einen Waypoint 
            SetRandomWayPoint();                                                    // und setzt ihn 
        }

        /* _rigidbody = GetComponent<Rigidbody>();
         _raumschiffAwarness = GetComponent<RaumschiffAwarness>();
         _targetDirection = transform.position;*/
    }

    private void FixedUpdate(){
        ToWayPointMovement();
        
        //FindAndDamageShip();
        
        if (_coolDown > 0){
            _coolDown -= Time.fixedDeltaTime;
        }
        else{
            RaumSchiffPlayer target = AquireTarget();
            if (target != null){
                LookAtTarget2D(target.transform.position);
                Schuss(target);
            }
        }
        
        if (hull <= 0){
            Destroy(gameObject);
            EnemyDestroyed.TrackGegnerDestroyed.Invoke();
            Debug.Log(EnemyDestroyed.TrackGegnerDestroyed);
        }
    }

    private void LookAtTarget2D(Vector3 targetPos){
        Vector3 direct = targetPos - transform.position;
        direct.z = 0;
        if (direct != Vector3.zero){
            float angle = Mathf.Atan2(direct.y, direct.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }
    }

    private RaumSchiffPlayer AquireTarget(){
        var ColliderRange = Physics.OverlapSphere(transform.position, Range, LayerMask.GetMask("Player"));
        RaumSchiffPlayer targetCandidate = null;
        foreach (var collider in ColliderRange){
            if (collider.GetComponent<RaumSchiffPlayer>() != null){
                targetCandidate = collider.GetComponent<RaumSchiffPlayer>();
                break;
            }
        }

        //if (targetCandidate == null) return targetCandidate;
        return targetCandidate;
    }

    

    private void ToWayPointMovement(){
        Vector3 targetPos = wayPoints[_currentWaypointCount].position;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, _speed * Time.deltaTime);   // Gegner fliegt zum Waypoint 
        if (Vector3.Distance(transform.position, targetPos) <= _arrivalDistance){                                                // Wenn der Gegner am Waypoint angekommen ist 
            SetRandomWayPoint();                                                                                                // setze neuen Waypoint 
        }
    }
    
    private void SetRandomWayPoint(){
        _currentWaypointCount = Random.Range(0, wayPoints.Count);
    }
    protected void Schuss(RaumSchiffPlayer target){
        Debug.Log("RaumschiffEnemy.Schuss wurde gecalled");
        //Vector3 directionPlayer = target.transform.position - LaserSpawner.position;
        //Quaternion rotationPlayer = Quaternion.LookRotation(directionPlayer);
        GameObject laser = Instantiate(Weapon[0].Laser, LaserSpawner.position, LaserSpawner.rotation);
        Collider colliderEnemy = laser.GetComponent<Collider>();
        Collider colliderLaser = GetComponent<Collider>();
        if (colliderEnemy != null && colliderLaser != null){
            Physics.IgnoreCollision(colliderEnemy, colliderLaser);
        }
        //Physics.IgnoreCollision(laser.GetComponent<Collider>(),GetComponent<Collider>());
        laser.GetComponent<Rigidbody>().AddForce(laser.transform.up * 100,ForceMode.Impulse);
         
        //laser.transform.LookAt(target.transform);
        _coolDown = 1 / Mathf.Max(fireRate, 0.002f);
    }
    
    
    /*private void FixedUpdate(){
       UpdateTargetDirection();
       RotateTowardsTarget();
       SetVelocity();
    }
   
    private void UpdateTargetDirection(){
           RandomDirection();
           HandlePlayerTargeting();
       }
   
    private void HandlePlayerTargeting(){
        if (_raumschiffAwarness.AwareOfThePlayer){
            _targetDirection = _raumschiffAwarness.DirectionToPlayer;
        }
    }
    
    private void RotateTowardsTarget(){   
        float targetAngle = Mathf.Atan2(_targetDirection.y, _targetDirection.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.LookRotation(_targetDirection, transform.up);
        Quaternion rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed);

        _rigidbody.MoveRotation(rotation);
    }

    private void SetVelocity(){
        _rigidbody.linearVelocity = transform.forward * _speed;
    }
    
    private void RandomDirection(){
        _changeDirectionCoolDown -= Time.deltaTime;

        if (_changeDirectionCoolDown <= 0){
            float angleChange = Random.Range(-45f, 45f);
            Quaternion rotation = Quaternion.AngleAxis(angleChange, transform.right);
            _rigidbody.rotation = rotation;
            _targetDirection = rotation * _targetDirection;

            _changeDirectionCoolDown = Random.Range(1f, 5f);
        }
    }*/
}