using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class graczek : MonoBehaviour
{
     public float speed = 5;
     public float jumpForce = 10;
     public Rigidbody2D rb;
     private bool dotyk;
  
     public GameObject siekiera;
     

    void Start()
    {
        
         
    }

    void Update()
    {
        
        Move();
        jump();
       
       
       
      
       


    }
  

    void Move()
    {
        float horizontal = Input.GetAxis("Horizontal");
       transform.position = new Vector3(transform.position.x + horizontal *  speed * Time.deltaTime, transform.position.y , transform.position.z);
        
        
        
          
       

        
    }
    void jump()
    {
        if(dotyk == true)
        {
             if( Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
            dotyk = false;
        }
       
            
        }
    
       
       
        
        
    }
}
