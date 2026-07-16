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
        

        /*if (_rigidbody != null){
            _rigidbody.linearVelocity = Vector3.up * force;
        }*/
       // weapon = GameObject.FindGameObjectWithTag("Player");
       
       // Bewegung nach oben
       
    }

    private void Update(){
        LifeTimeLaser();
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
}
