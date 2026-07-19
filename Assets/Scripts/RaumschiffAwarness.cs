using System;
using UnityEngine;

public class RaumschiffAwarness : MonoBehaviour
{
    
    // Ursprüngliche Idee wie der Player getrackt werden sollte 
    
    
    public bool AwareOfThePlayer{ get; private set; }
    public Vector3 DirectionToPlayer{ get; private set; }

    [SerializeField] 
    public float _playerAwrenessDistance;

    private Transform _player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start(){
        _player = FindAnyObjectByType<RaumSchiffPlayer>().transform;
    }


    // Update is called once per frame
    void Update(){
        Vector3 enemyToPlayerVector = _player.position - transform.position;
        DirectionToPlayer = enemyToPlayerVector.normalized;

        if (enemyToPlayerVector.magnitude <= _playerAwrenessDistance){
            AwareOfThePlayer = true;
        }
        else{
            AwareOfThePlayer = false;
        }
    }
}
