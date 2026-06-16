using UnityEngine;
using UnityEngine.InputSystem;

public class RaumSchiffPlayer : Raumschiff
{
    public Lasers lasers;
    [SerializeField] private float Speed;
    private void Update(){
        Movement();
        
        if (Mouse.current.leftButton.wasPressedThisFrame){
            Shoot();
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame){
            Shoot();
        }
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
    protected override void Shoot(){
        var newLaser = Instantiate(lasers.Laser, transform.position, Quaternion.identity);
        var LaserPos = newLaser.transform.position;
        LaserPos.y = newLaser.transform.position.y;
        newLaser.transform.position = LaserPos;
        
    }
}