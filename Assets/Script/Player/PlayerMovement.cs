using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public int playerSpeed = 5;
    public int playerJumpHeight = 2;

    int currentSpeed;
    int weight;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void MoveForward()
    {
        transform.Translate(Vector3.right * playerSpeed * Time.deltaTime);
    }
}
