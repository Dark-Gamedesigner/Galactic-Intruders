using UnityEngine;
using UnityEngine.InputSystem;

public class RaumSchiffPlayer : Raumschiff
{
    [SerializeField]
    private float Speed = 1f;
    private void Update(){
        Movement();
    }

    protected override void Movement(){
        
        var MousePos = Mouse.current.position.value;
        Plane Spielfeld = new Plane(Vector3.forward, Vector3.zero);
        Ray MausStrahl = Camera.main.ScreenPointToRay(MousePos);
        Spielfeld.Raycast(MausStrahl, out float Distanz);
        Vector3 SollPos = MausStrahl.GetPoint(Distanz);
        
        float stepThisFrame = (Speed * Time.deltaTime);
        transform.position = Vector3.MoveTowards(transform.position, SollPos, stepThisFrame);
    }
    
    
}