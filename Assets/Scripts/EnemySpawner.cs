using UnityEngine;
using System.Collections.Generic;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemy;
    //[SerializeField] private GameObject _bossEnemy;
    
    [SerializeField] private List<Transform> wayPoints;

    [SerializeField] private float minSpawnTime;
    [SerializeField] private float maxSpawnTime;
    private float _nextSpawnTime;
    private float _bossSpawntime = 300;
    
    private int spawnNumber;
    public List<Transform> EnemyWayPoints => wayPoints;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetNextSpawnTime();
    }

    // Prüft wann Gegner Spawnen dürfen 
    void Update(){
        _nextSpawnTime -= Time.deltaTime;                                           // Zeit bis zum nächsten Spawnen
        if (_nextSpawnTime <= 0 ){                                                  // Nummer an Gegner die Spawnen innerhalb der Spawntime
            Instantiate(_enemy, transform.position, Quaternion.identity);           // Erzeugt dann einen Gegner
            SetNextSpawnTime();                                                     // setzt die Nächste Spawnzeit
        }
    }
    
    // Die Zeit in der Gegner Spawnen
    private void SetNextSpawnTime(){
        _nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }
}