using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;
    public float verticalInput;
    public GameManager gameManager;
    public bool planeIsHit = false;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("Logic").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!planeIsHit)
        {
            // get the user's vertical input
            verticalInput = Input.GetAxis("Vertical");

            // move the plane forward at a constant rate
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

            // tilt the plane up/down based on up/down arrow keys
            transform.Rotate(Vector3.left * rotationSpeed * verticalInput * Time.deltaTime);
        }
        else
        {
            transform.Translate(Vector3.down * 1f * Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        gameManager.gameOver();
        planeIsHit = true;
    }
}
