using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody rb;
    public Transform playerCheck;
    public float ForwardForce = 800f;
    public float SideForce = 700f;
    public float JumpForce = 700f;
    public Rigidbody rb1;
    public Rigidbody rb2;
    public Rigidbody rb3;
    public Rigidbody rb4;
    public Rigidbody rb5;
    public Rigidbody rb6;
    public Rigidbody rb7;
    GameObject obj;

    void Start()
    {
        //rb.AddForce(0, 200, 500);
        obj = GameObject.Find("checkpoint");
    }

    // Update is called once per frame
    void Update()
    {
        //rb.AddForce(0, 0, ForwardForce * Time.deltaTime);
        if (Input.GetKey("d") || Input.GetKey(KeyCode.RightArrow))
        {
            rb.AddForce(SideForce * Time.deltaTime, 0, 0,ForceMode.VelocityChange);
        }
        else if (Input.GetKey("a")|| Input.GetKey(KeyCode.LeftArrow))
        {
            rb.AddForce(-SideForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        else if (Input.GetKey("w") || Input.GetKey("up"))
        {
            rb.AddForce(0, 0, ForwardForce * Time.deltaTime, ForceMode.VelocityChange);

        }
        else if (Input.GetKey("s")|| Input.GetKey("down"))
        {
            rb.AddForce(0, 0, -ForwardForce * Time.deltaTime, ForceMode.VelocityChange);
        }
        if(playerCheck.position.z > obj.transform.position.z)
        {
            rb1.useGravity = true;
            rb2.useGravity = true;
            rb3.useGravity = true;
            rb4.useGravity = true;
            rb5.useGravity = true;
            rb6.useGravity = true;
            rb7.useGravity = true;

        }
        if(playerCheck.position.y< -1f){
            FindFirstObjectByType<GameManager>().EndGame();
        }
    }
}
