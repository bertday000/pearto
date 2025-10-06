using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankScript : MonoBehaviour
{
    [Header("Tank Movement")]
    public float moveSpeed;
    public float verticalInput;
    public float horizontalInput;
    public Rigidbody rb;
    public float RotationSpeed;

    [Header("Tank Shoot")]
    [SerializeField] GameObject Bullet;
    [SerializeField] float BulletSpeed;
    [SerializeField] Transform spawnPos;
    [SerializeField] float bulletLifetime = 3f; 

    void checkInput()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        if (verticalInput < 0)
        {
            horizontalInput = -Input.GetAxis("Horizontal");
        }

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void TankMove()
    {
        Vector3 move = transform.forward * moveSpeed * verticalInput;
        rb.velocity = move;
        transform.Rotate(0, horizontalInput * RotationSpeed, 0);
    }

    void Shoot()
    {
        GameObject Bulletclone = Instantiate(Bullet, spawnPos.position, spawnPos.rotation);
        Rigidbody BulletRb = Bulletclone.GetComponent<Rigidbody>();
        BulletRb.velocity = spawnPos.forward * moveSpeed * BulletSpeed;

        
        if (Bulletclone != null)
        {
            Destroy(Bulletclone, bulletLifetime);
        }

      
    }

    void Start()
    {
        
    }

    void Update()
    {   
        checkInput();
        TankMove();
    }
}

