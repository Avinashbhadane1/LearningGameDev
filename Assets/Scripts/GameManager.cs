using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
     bool gameHasEnded = true;
     public float restartDelay = 1f;
     public GameObject completLevelUI;
     public void completedLevel(){
        completLevelUI.SetActive(true);
     }
    public void EndGame()
    {
        if(gameHasEnded){
            Debug.Log("Game Over!");
            gameHasEnded = false;
            Invoke("Restart", restartDelay);
        }
        
        
    }
    void Restart(){
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
