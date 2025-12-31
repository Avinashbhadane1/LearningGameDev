using UnityEngine;
using UnityEngine.SceneManagement;
public class EndTrigger : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(){
        if(SceneManager.GetActiveScene().buildIndex!=1){
            gameManager.completedLevel();
        }
    }
}
