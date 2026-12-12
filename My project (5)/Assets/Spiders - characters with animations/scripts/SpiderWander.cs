using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderWander : MonoBehaviour
{
    public float speed = 4f;            
    public float resetDistance = 12f; 
    public string walkBoolName = "isWalking"; 
    private Vector3 startPosition;
    private Animator anim;


    void Start()
    {
        startPosition = transform.position;
        anim = GetComponentInChildren<Animator>();

        if (anim != null && !string.IsNullOrEmpty(walkBoolName))
        {
            anim.SetBool(walkBoolName, true); 
        }
    }

    
    void Update()
    {
        
        transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);

        
        if (Vector3.Distance(startPosition, transform.position) >= resetDistance)
        {
            transform.position = startPosition;
        }
    }

}

