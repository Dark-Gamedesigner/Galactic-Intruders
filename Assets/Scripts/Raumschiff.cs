using System;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public abstract class Raumschiff : MonoBehaviour
{
    public int hull;
    public int shield;
    public Plane Spielfeld = new Plane(Vector3.forward, Vector3.zero);
    protected float _nextEnemy;
    
    protected virtual void Movement(){ }
    protected virtual void Shoot(){}

    protected virtual void DemageToShip( int incomingDemage){
        int wouldBeShield = shield - incomingDemage;
        if (wouldBeShield <= 0){
            wouldBeShield = 0;
        }
        int wouldBeHull = hull - incomingDemage; 
        if (wouldBeHull <= 0){
            wouldBeHull = 0;
        }

        shield = wouldBeShield;
        hull = wouldBeHull; 
        Destroy(gameObject);
    }

    /*protected virtual bool Dummy(){
        float distanceThisFrame = Time.deltaTime;
        bool hasHit = Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
            distanceThisFrame + Single.Epsilon, LayerMask.GetMask("Player", "Enemy", "BossEnemy"));
        if (hasHit){
            var enemyComponent = hit.collider.GetComponent<RaumSchiffPlayer>();
            enemyComponent?.DemageToShip(0);
        }
        return hasHit;
    }*/
   
}
