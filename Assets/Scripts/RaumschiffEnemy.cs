using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;


public class RaumschiffEnemy: Raumschiff
{
    private float normalEnemy;
    
    [SerializeField] private float _speed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _coolDown;
    [SerializeField] private float _changeDirectionCoolDown;
    [SerializeField] private float arrivalDistance;
    
    [SerializeField] private int _currentWaypointCount;
    
    private Vector3 _targetDirection;
    
    private RaumschiffAwarness _raumschiffAwarness;
    
    private Rigidbody _rigidbody;

    public LayerMask Enemy;

    //[SerializeField] private List<Transform> waypoints;
    [SerializeField] private List<Transform> wayPoints;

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
        if (wayPoints.Count <= 0){
            wayPoints = FindAnyObjectByType<EnemySpawner>().EnemyWayPoints;
            SetRandomWayPoint();
        }
        Debug.Log(wayPoints);

        /* _rigidbody = GetComponent<Rigidbody>();
         _raumschiffAwarness = GetComponent<RaumschiffAwarness>();
         _targetDirection = transform.position;*/
    }

    private void FixedUpdate(){
        Vector3 targetPos = wayPoints[_currentWaypointCount].position;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) <= arrivalDistance){
            SetRandomWayPoint();
        }
    }

    private void SetRandomWayPoint(){
        _currentWaypointCount = Random.Range(0, wayPoints.Count);
    }

    /* protected override void Movement(){
        
    }

   private void FixedUpdate(){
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
       
        //float targetAngle = Mathf.Atan2(_targetDirection.y, _targetDirection.x) * Mathf.Rad2Deg;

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
