using UnityEngine;
using UnityEngine.SceneManagement;

public class SzenenWechsel : MonoBehaviour
{
   public void OnClickButton(string value){
      SceneManager.LoadScene(value);
   }
}
