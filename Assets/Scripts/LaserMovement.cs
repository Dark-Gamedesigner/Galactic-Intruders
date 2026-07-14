using System;
using UnityEngine;

public class LaserMovement : MonoBehaviour
{
    public float force = 30;

    public Rigidbody _rigidbody;

    //public Lasers LaserLifeTime;
    [SerializeField] private float _lifetime;
    [SerializeField] private float _laserSpeed; 
    public EnumRaumschiffTypes RaumschiffTypes{ get; set; }
    public int attack;

    private LayerMask _targetRaumschiff;
   // public GameObject weapon;

    //public int currentDemage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
       // weapon = GameObject.FindGameObjectWithTag("Player");
       
       // Bewegung nach oben
        
    }

    private void Update(){
        LifeTimeLaser();
        FindAndDamageShip();
            
    }

    public void LaserSetUp(Vector3 direction, EnumRaumschiffTypes types){
        RaumschiffTypes = types;
        direction.z = 0;
        direction.Normalize();
        
        // Rotation für 2D Berechnung
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Deg2Rad;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        
        _rigidbody.linearVelocity = transform.up * force;
        if (RaumschiffTypes == EnumRaumschiffTypes.Gegner){
            _targetRaumschiff = LayerMask.GetMask("Player");
        }
        else if (RaumschiffTypes == EnumRaumschiffTypes.Spieler){
            _targetRaumschiff = LayerMask.GetMask("Enemy");
        }
        transform.up = direction;
    }

    private void OnCollisionEnter(Collision other){
        Raumschiff ship = other.gameObject.GetComponent<Raumschiff>();
        if (ship == null) return;
        if (RaumschiffTypes == EnumRaumschiffTypes.Spieler && ship is RaumschiffEnemy){
            ship.DamageToShip(attack);
            Destroy(gameObject);
        }

        if (RaumschiffTypes == EnumRaumschiffTypes.Gegner && ship is RaumSchiffPlayer){
            ship.DamageToShip(attack);
            Destroy(gameObject);
        }
    }
    
    public void LifeTimeLaser(){
        if ( _lifetime <= 0){
            Destroy(gameObject);
        }

        _lifetime -= Time.deltaTime;
    }
    
    private void FindAndDamageShip(){
        float distanceThisFrame = _laserSpeed * Time.deltaTime;
        bool hitSpacecraft = Physics.Raycast(transform.position, transform.up, out RaycastHit hit,
            distanceThisFrame + Single.Epsilon, LayerMask.GetMask("Player"));
        if (hitSpacecraft){
            var RaumschiffPlayerComponent = hit.collider.GetComponent<RaumSchiffPlayer>();
            RaumschiffPlayerComponent?.DamageToShip(attack);
            Destroy(gameObject);
        }
    }
    
}
