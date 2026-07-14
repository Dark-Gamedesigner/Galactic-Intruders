using UnityEngine;
using UnityEngine.Events;

public class EnemyDestroyed : MonoBehaviour
{
    public static UnityEvent TrackGegnerDestroyed  = new() ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private int enemyDestroyed;

    // Update is called once per frame
    void Update(){
        TrackGegnerDestroyed.AddListener(TrackEnemy);
    }

    public void TrackEnemy(){
        enemyDestroyed ++;
    }
}
