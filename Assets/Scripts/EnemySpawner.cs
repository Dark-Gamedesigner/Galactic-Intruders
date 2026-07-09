using UnityEngine;
using System.Collections.Generic;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemy;
    [SerializeField] private GameObject _bossEnemy;
    [SerializeField] private List<Transform> wayPoints;

    [SerializeField] private float minSpawnTime;
    [SerializeField] private float maxSpawnTime;
    private float _nextSpawnTime;
    private int spawnNumber;
    private float _bossSpawntime = 300;

    public List<Transform> EnemyWayPoints => wayPoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetNextSpawnTime();
    }

    // Update is called once per frame
    void Update(){
        _nextSpawnTime -= Time.deltaTime;                                           // Zeit bis zum nächsten Spawnen
        //_bossSpawntime -= Time.time;                                              
        if (_nextSpawnTime <= 0 && spawnNumber <= 2){                               // Nummer an Gegner die Spawnen innerhalb der Spawntime
            Instantiate(_enemy, transform.position, Quaternion.identity);           // Erzeugt dann einen Gegner
            SetNextSpawnTime();
        }

        /*if (_bossSpawntime <= 0){
            Instantiate(_bossEnemy, transform.position, Quaternion.identity);
        }*/
    }

    private void SetNextSpawnTime(){
        _nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }
    
    // TODO Zeitstempel wann spiel gestartet ist
    
    /*private void BossSpawnTime(){
        _bossSpawntime 
    }*/
}
