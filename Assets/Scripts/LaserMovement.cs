using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

public class LaserMovement : MonoBehaviour
{
    [SerializeField] private float _lifetime;
    [SerializeField] private float _laserSpeed; 
    
    public EnumRaumschiffTypes RaumschiffTypes{ get; set; }
    
    public int attack;

    private LayerMask _targetRaumschiff;
    
    // Es wird stetig geprüft wie lange die Laser existent bleiben sollen
    private void Update(){
        LifeTimeLaser();
    }

    
    // Diese Funktion prüft ob eine Kollision mit einem Gegner oder Player geschieht und dann Schaden verursacht wird
    private void OnTriggerEnter(Collider other){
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
    
    // Diese Funktion misst die Lebensdauer des Lasers
    public void LifeTimeLaser(){
        if ( _lifetime <= 0){
            Destroy(gameObject);
        }

        _lifetime -= Time.deltaTime;
    }
}