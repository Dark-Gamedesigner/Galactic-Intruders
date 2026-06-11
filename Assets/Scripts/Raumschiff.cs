using UnityEngine;

public abstract class Raumschiff : MonoBehaviour
{
    public int hull;
    public int shield;
    
    protected virtual void Movement(){ }
    protected virtual void Shoot(){}
    protected virtual void DemageToShip(){}
   
}
