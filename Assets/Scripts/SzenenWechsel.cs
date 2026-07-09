using UnityEngine;
using UnityEngine.SceneManagement;

public class SzenenWechsel : MonoBehaviour
{
   
   // Wechsel der Szene oder Level
   public void OnClickButton(string value){
      SceneManager.LoadScene(value);
   }
}
