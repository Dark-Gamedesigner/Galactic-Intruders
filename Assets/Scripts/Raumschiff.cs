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
        
        int wouldBeShield = shield - attack;
        if (wouldBeShield <= 0){
            wouldBeShield = 0;
        }
        int wouldBeHull = hull - attack; 
        if (wouldBeHull <= 0){
            wouldBeHull = 0;
        }

        shield = wouldBeShield;
        hull = wouldBeHull; 
        //Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision other){
        if (other.gameObject.layer == LayerMask.NameToLayer("Player")){
            var enemyComponent = other.collider.GetComponent<RaumSchiffPlayer>();
            enemyComponent?.DemageToShip();
        }
        else {
            var playerComponent = other.collider.GetComponent<RaumschiffEnemy>();
            playerComponent?.DemageToShip();
        }
    }
}
