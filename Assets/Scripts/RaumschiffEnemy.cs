using System;
using System.Collections.Generic;
using NUnit.Framework.Internal.Filters;
using UnityEngine;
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
    [SerializeField] private float _laserSpeed;
    [SerializeField] private float _laserCoolDown;

    
    [SerializeField] private int _currentWaypointCount;
    
    private Vector3 _targetDirection;
    
    //private RaumschiffAwarness _raumschiffAwarness;
    
    private Rigidbody _rigidbody;
    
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
        
        FindAndDamageShip();
        _laserCoolDown -= Time.deltaTime;
        if (_laserCoolDown <= 0){
            var target = AquireTarget();
            if (target){
                transform.LookAt(target.transform.position);
                Schuss(FindFirstObjectByType<RaumSchiffPlayer>());
            }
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

        if (targetCandidate == null) return targetCandidate;
        return targetCandidate;
    }

    private void FindAndDamageShip(){
        float distanceThisFrame = _laserSpeed * Time.deltaTime;
        bool hitSpacecraft = Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
            distanceThisFrame + Single.Epsilon, LayerMask.GetMask("Player"));
        if (hitSpacecraft){
            var RaumschiffPlayerComponent = hit.collider.GetComponent<RaumSchiffPlayer>();
            RaumschiffPlayerComponent?.DamageToShip(attack);
            Destroy(gameObject);
        }
        transform.Translate(0, 0, distanceThisFrame);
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
        GameObject laser = Instantiate(Weapon[0].Laser, LaserSpawner.position, LaserSpawner.rotation); 
        Physics.IgnoreCollision(laser.GetComponent<Collider>(),GetComponent<Collider>()); 
        laser.transform.LookAt(target.transform.position);
        _laserCoolDown = 1 / Mathf.Max(Weapon[0].fireRateLaser, 0.002f);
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