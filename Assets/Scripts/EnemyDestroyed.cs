using UnityEngine;
using UnityEngine.Events;

public class EnemyDestroyed : MonoBehaviour
{
    public static UnityEvent TrackGegnerDestroyed  = new() ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private int enemyDestroyed;

    // Update prüft jedes mal ob ein Gegner zerstört wurde
    void Update(){
        TrackGegnerDestroyed.AddListener(TrackEnemy);
    }

    // In dieser Funktion werden die zerstörten Gegner gezählt
    public void TrackEnemy(){
        enemyDestroyed ++;
    }
}
