using UnityEngine;

[CreateAssetMenu(fileName = "RaumschiffEnemyTypes", menuName = "Scriptable Objects/RaumschiffEnemyTypes")]
public class RaumschiffEnemyTypes : ScriptableObject
{
    public GameObject normaleEnemy = null;
    public GameObject bossEnemy = null;

    public float laserRate;
    public float range;
    public float spread;
}
