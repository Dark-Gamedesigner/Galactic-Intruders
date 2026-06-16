using UnityEngine;

public abstract class Raumschiff : MonoBehaviour
{
    public int hull;
    public int shield;
    public Plane Spielfeld = new Plane(Vector3.forward, Vector3.zero);
    protected float _nextEnemy;
    
    protected virtual void Movement(){ }
    protected virtual void Shoot(){}
    protected virtual void DemageToShip(){}
   
}
