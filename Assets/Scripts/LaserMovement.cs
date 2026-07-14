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
   // public GameObject weapon;

    //public int currentDemage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
       // weapon = GameObject.FindGameObjectWithTag("Player");
       
       // Bewegung nach oben
        _rigidbody.linearVelocity = transform.up * force;
    }

    private void Update(){
        LifeTimeLaser();
        FindAndDamageShip();
            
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
