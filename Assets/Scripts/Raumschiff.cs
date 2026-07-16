using System;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public abstract class Raumschiff : MonoBehaviour
{
    public int hull;
    public int shield;
    public int attack;
    
    [SerializeField] protected float fireRate;
    
    public Plane Spielfeld = new Plane(Vector3.forward, Vector3.zero);
    
    protected float _nextEnemy;
    
    protected virtual void Movement(){ }

    protected virtual void Shoot(){
    
    }
    
    // Schaden für die Schiffe
    public virtual void DamageToShip(int amount){
        
        if (shield == 0){
            hull -= amount;
        }
        else{
            shield -= amount;
            if (shield <= 0) shield = 0;
        }
        Debug.Log(amount);
    }

    // Bei Collision soll Damage passieren
    /*private void OnCollisionEnter(Collision other){
        if (other.gameObject.layer != gameObject.layer){
            DamageToShip(attack);
        }
    }*/
    
}
