using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header ("Patrol Points")]
    [SerializeField]private Transform leftEdge;
    [SerializeField]private Transform rightEdge;
    [Header ("Enemy")]
    [SerializeField] private Transform enemy;

    [Header("Parametri")]
    [SerializeField] private float speed;
    private Vector3 initScale;
    private bool movingLeft;

    [SerializeField]private float idleDuration;
   private float idleTimer;

    [SerializeField]private Animator anim;
    private void Awake()
    {
        initScale = transform.localScale*7;
    }
    private void OnDisable()
    {
        anim.SetBool("moving", false); //ko klicemo disable za napad igralca, se izvede ta linja
    }
    private void Update()
    {
        if (movingLeft)
        {
            if(enemy.position.x>=leftEdge.position.x)
            MoveInDirection(-1);
            else
            {
                //spremenimo smer
                DirectionChange();
            }
        } else
        {
            if(enemy.position.x<=rightEdge.position.x)
            MoveInDirection(1);
            else 
            { 
                //spremenimo smer
                DirectionChange();
            }
        }
    }
    private void DirectionChange()
    {
        anim.SetBool("moving", false);
        idleTimer += Time.deltaTime;
        if(idleTimer > idleDuration)
        movingLeft =!movingLeft;
    }
    private void MoveInDirection(int _direction)
    {
        idleTimer = 0;
        anim.SetBool("moving", true);
        //obracanje enemy-a levo-desno
        enemy.localScale = new Vector3(Mathf.Abs(initScale.x) * _direction, initScale.y, initScale.z);


        //premikanje v doloceno smer

        enemy.position = new Vector3(enemy.position.x + Time.deltaTime * _direction * speed, enemy.position.y, enemy.position.z);
    }
}
