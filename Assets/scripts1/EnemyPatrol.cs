using System;
using System.Collections;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{

    public GameObject[] wayPoints;
    public Transform[] patrolPoints; 
    public int targetPoint; 
    public float speed;
    public Boolean waiting;

    public float rotationSpeed;
    void Start()
    {
        targetPoint = 0;
        waiting = false;
    }

    void Update()
    {
        if(waiting != true)
        {
            rotateEnemy();
        }  
        if(transform.position.x == patrolPoints[targetPoint].position.x && transform.position.y == patrolPoints[targetPoint].position.y  )
        {
            waiting = true;
            StartCoroutine(waitSeconds());
            increaseTargetInt();
        }
        if(waiting != true)
        {
            transform.position = Vector3.MoveTowards(transform.position, patrolPoints[targetPoint].position, speed * Time.deltaTime);
        }
        
    }


    void increaseTargetInt()
    {
 
        targetPoint++;
        if(targetPoint >= patrolPoints.Length)
        {
            targetPoint = 0; 
        }
    }

    void rotateEnemy()
    {
        Transform target = patrolPoints[targetPoint];
        Vector3 targetDirection = target.position - transform.position;
        float singleStep = speed * Time.deltaTime;
        Vector3 newDirection = Vector3.RotateTowards(transform.forward, targetDirection, singleStep, 0.0f);
        transform.rotation = Quaternion.LookRotation(newDirection);
    }

    IEnumerator waitSeconds()
    {
        Debug.Log("Hi");
        yield return new WaitForSeconds(2f);
        waiting = false;
    }

}
