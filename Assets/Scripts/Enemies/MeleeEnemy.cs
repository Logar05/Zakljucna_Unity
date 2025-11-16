using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    
    [SerializeField]private float attackCooldown;
    [SerializeField]private float range;
    [SerializeField]private float colliderDistance;
    [SerializeField]private int damage;
    [SerializeField]private BoxCollider2D boxCollider;
    private float cooldownTimer = Mathf.Infinity;
    [SerializeField] private LayerMask playerLayer;
    //reference
    private Animator anim;
    private Health playerHealth;
    private EnemyPatrol enemyPatrol;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol=GetComponentInParent<EnemyPatrol>();
    }
    private void Update()
    {
        cooldownTimer += Time.deltaTime;
        //igralec v fov-ju nasprotnika
        if (PlayerInSight())
        {
            if (cooldownTimer >= attackCooldown)
            {
                //napad
                cooldownTimer = 0;
                anim.SetTrigger("meleeAttack");
            }
        }
        if(enemyPatrol != null) 
        {
            enemyPatrol.enabled=!PlayerInSight(); //patrol enemy-a se izklopi (se ustavi premikati), kadar je igralec viden, da ga napade
        }
    }
    private bool PlayerInSight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x *range, boxCollider.bounds.size.y, boxCollider.bounds.size.z),
            0, Vector2.left, 0, playerLayer);
        if (hit.collider != null)
        {
            playerHealth = hit.transform.GetComponent<Health>();
        }
        return hit.collider !=null; 
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance, 
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }
    private void damagePlayer()
    {
        if(PlayerInSight())
        {
            //damage na igralca se izvede le èe je v trenutku ko se izvede event v animaciji se vedno v polju nevarnosti
            playerHealth.TakeDamage(damage);

        }
    }
}
