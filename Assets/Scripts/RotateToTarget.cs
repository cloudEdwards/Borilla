using System.Collections;
using System. Collections.Generic;
using UnityEngine;

public class RotateToTarget: MonoBehaviour
{
    public float rotationSpeed = 25f;
    private Vector2 direction;
    public float moveSpeed = 10f;
    public Rigidbody2D rb;

    void FixedUpdate()
    {
        direction = rb.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf. Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis (angle, Vector3.forward) ;
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time. deltaTime);
        transform.position = Vector2.MoveTowards(transform.position, rb.transform.position, moveSpeed * Time.deltaTime);
    }
}