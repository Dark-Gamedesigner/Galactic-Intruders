using UnityEngine;

public class Spielfeld : MonoBehaviour
{
    
    //TODO Hintergrund beweglich 
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Erzeugen des Spielers beim Start
        Instantiate(Player, transform.position, transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
