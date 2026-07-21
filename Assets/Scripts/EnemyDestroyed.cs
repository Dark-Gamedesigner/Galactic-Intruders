using UnityEngine;
using UnityEngine.Events;

public class EnemyDestroyed : MonoBehaviour
{
    public static UnityEvent TrackGegnerDestroyed  = new() ;

    public GameObject BossEnemy;
    private int enemyDestroyed;

    // Update prüft jedes mal ob ein Gegner zerstört wurde
    void Update(){
        TrackGegnerDestroyed.AddListener(TrackEnemy);
        // Wenn 30 zerstörte Gegener dann spawnt der Boss
        if (enemyDestroyed == 30){
            Instantiate(BossEnemy, transform.position, transform.rotation);
        }
    }

    // In dieser Funktion werden die zerstörten Gegner gezählt
    public void TrackEnemy(){
        enemyDestroyed ++;
    }
}
