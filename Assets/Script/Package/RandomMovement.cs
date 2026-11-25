using UnityEngine;

public class RandomMovement : MonoBehaviour
{

public float jumpForce = 5f;
public float horizontalSpeed = 2f;
private Rigidbody rb;

    
void Start()
    //Gets the rigidbody component and makes it move upward at a certain speed.
{
    rb = GetComponent<Rigidbody>();
}

    //Pressing left ctrl makes the box move randomly. I put an input for testing purposes first.
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftControl))
        {
    //Supposedly, line 23 makes the body move upward then left to right. If you can simplify it, please do :<
            float direction = Random.Range(0, 2) * 2 - 1;
            rb.linearVelocity = new Vector3(direction * horizontalSpeed, jumpForce, 0f);
        }
    }
}
