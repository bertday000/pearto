using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    
    Material BulletMat;


    void Start()
    {
        BulletMat = GetComponent<MeshRenderer>().material;
        Destroy(gameObject, 2);
    }

    
    void Update()
    {
        
    }


    private void OnTriggerEnter(Collider other) 
    {
        MeshRenderer enemyRend =other.GetComponent<MeshRenderer>();
        enemyRend.material = BulletMat;    
    }
}
