using System;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public abstract class Raumschiff : MonoBehaviour
{
    public int hull;
    public int shield;
    public int attack;
    
    public Plane Spielfeld = new Plane(Vector3.forward, Vector3.zero);
    
    protected float _nextEnemy;
    
    protected virtual void Movement(){ }
    protected virtual void Shoot(){}

    protected virtual void DemageToShip(){
        //incomingDemage = null;
        if (shield == 0){
            hull -= attack;
        }
        else{
            shield -= attack;
            if (shield <= 0) shield = 0;
        }
        Debug.Log(shield);
        //Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision other){
        if (other.gameObject.layer != gameObject.layer){
            
            DemageToShip();
        }
    }
}
