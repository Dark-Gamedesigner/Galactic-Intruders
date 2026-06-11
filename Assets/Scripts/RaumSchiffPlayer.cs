using UnityEngine;
using UnityEngine.InputSystem;

public class RaumSchiffPlayer : Raumschiff
{
    [SerializeField]
    private float Speed = 20f;
    private void Update(){
        Movement();
    }

    protected override void Movement(){
        
        var MousePos = Mouse.current.position.value;
        Ray MausStrahl = Camera.main.ScreenPointToRay(MousePos);
        Spielfeld.Raycast(MausStrahl, out float Distanz);
        Vector3 SollPos = MausStrahl.GetPoint(Distanz);
        
        float stepThisFrame = (Speed * Time.deltaTime);
        transform.position = Vector3.MoveTowards(transform.position, SollPos, stepThisFrame);
    }
        // TODO Schuss
        // TODO Schuss streuung
    protected void Shoot(RaumschiffEnemyType target){
       //var laser = Instantiate()
    }
}