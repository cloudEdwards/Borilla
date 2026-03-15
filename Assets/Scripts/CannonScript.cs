using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : MonoBehaviour
{

    public float power = 20;
    public GameObject cannonball;

    // timing
    private float nextActionTime = 0.0f;
    public float period = 0.5f;


    // Start is called before the first frame update
    void Start()
    {        
        
    }

    // Update is called once per frame
    void Update()
    {

         if (Time.time > nextActionTime ) {
            nextActionTime += period;
            // FIRE CANNONBALL!!

            // Instantiate the projectile at the position and rotation of this transform
            GameObject clone;
             clone = Instantiate(cannonball, transform.position, transform.rotation);
        
            // Give the cloned object an initial velocity along the current
            // object's Z axis
            clone.GetComponent<Rigidbody2D>().velocity = new Vector2(power, 0);

            Debug.Log("FIRING MA LAZAAAR!!");

         }
        
    }
}
