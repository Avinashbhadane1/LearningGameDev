using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerMovement movement;
    public Transform pla;
    void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.tag == "Obstacle")
        {
            Debug.Log("Collision with obstacle detected!");
            movement.enabled = false;
            FindFirstObjectByType<GameManager>().EndGame();
        }
    }
}
