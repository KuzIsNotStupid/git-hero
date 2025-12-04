using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarPlayer : MonoBehaviour
{
    public float speed;
    private float movement;
    public float carForce;

    public Rigidbody2D backWheel;
    public Rigidbody2D frontWheel;
    public Rigidbody2D carRb;

    void Update()
    {
        movement = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        backWheel.AddTorque(-movement * speed * Time.fixedDeltaTime);
        frontWheel.AddTorque(-movement * speed * Time.fixedDeltaTime);
        carRb.AddTorque(-movement * carForce * Time.fixedDeltaTime);
    }
}
