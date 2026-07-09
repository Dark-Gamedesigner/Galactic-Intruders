using System;
using UnityEngine;

public class LaserMovement : MonoBehaviour
{
    public float force = 30;

    public Rigidbody _rigidbody;

    public Lasers LaserLifeTime;
    [SerializeField] private float _lifetime;
    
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
            
    }

    private void OnCollisionEnter(Collision other){
        if (other.gameObject.layer != gameObject.layer){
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
