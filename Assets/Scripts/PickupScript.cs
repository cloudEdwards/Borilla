using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupScript : MonoBehaviour
{
    // Example script that could be attached to the player
    // Example requires items to be tagged to be tagged "Pickup" for this to work.
    public int score;
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("EatTheBugs");

        if (other.tag == "Player")
        {
            score += 10;
            Destroy(gameObject); // Or whatever way you want to remove the coin.
        }
    }
}
