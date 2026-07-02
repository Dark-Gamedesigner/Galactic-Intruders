using System;
using UnityEngine;
using Random = UnityEngine.Random;


public class RaumschiffEnemy: Raumschiff
{
    private float normalEnemy;
    
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _rotationSpeed;

    private RaumschiffAwarness _raumschiffAwarness;
    //public RaumschiffEnemyTypes stats;

    [SerializeField] 
    private float _coolDown;
    [SerializeField]
    private float _changeDirectionCoolDown;

    private Vector3 _targetDirection;

    private Rigidbody _rigidbody;

    public LayerMask Enemy;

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
         _rigidbody = GetComponent<Rigidbody>();
         _raumschiffAwarness = GetComponent<RaumschiffAwarness>();
         _targetDirection = transform.position;
    }

   /* protected override void Movement(){
        
    }*/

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
    }
}
