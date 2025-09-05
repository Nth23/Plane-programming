using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropellerScript : MonoBehaviour
{
    public bool planeNotHit = true;
    public float rotorSpeed = 1000f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
            transform.Rotate(Vector3.forward * rotorSpeed * Time.deltaTime);

    }
}
