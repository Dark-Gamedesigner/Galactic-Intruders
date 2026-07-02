using System;
using UnityEngine;

public class LaserMovement : MonoBehaviour
{
    public float force = 30;
   
    public bool hit = false;

    public Rigidbody _rigidbody;
    
    public GameObject weapon;

    //public int currentDemage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        weapon = GameObject.FindGameObjectWithTag("Player");
     
        _rigidbody.linearVelocity = transform.up * force;
    }

    private void OnCollisionEnter(Collision collision){
        hit = true;
        DeleteLaser();
    }

    void DeleteLaser(){
        Destroy(gameObject);
    }
}
