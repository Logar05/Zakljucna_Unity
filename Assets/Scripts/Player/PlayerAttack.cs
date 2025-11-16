
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private Animator anim;
    private PlayerMovement playerMovement;
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] Swooshes;
    private float cooldownTimer=Mathf.Infinity;
    void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();

    }

    // Update is called once per frame
    private void Update()
    {
       /* if (Input.GetMouseButton(0) && cooldownTimer > attackCooldown && playerMovement.canAttack())
        {
            Attack();
        }*/
        cooldownTimer += Time.deltaTime;
    }
    private void Attack()
    {
        anim.SetTrigger("Attack");
        cooldownTimer = 0;
        //object pooling za boljši performance
        Swooshes[FindSwoosh()].transform.position = firePoint.position;
        Swooshes[FindSwoosh()].GetComponent<Projectile>().setDirection(Mathf.Sign(transform.localScale.x));


    }
    private int FindSwoosh() 
    {
        for (int i = 0; i < Swooshes.Length; i++)
        {
            if (!Swooshes[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    public void PerformAttack()
    {
        if (cooldownTimer > attackCooldown && playerMovement.canAttack())
        {
            Attack();
        }
    }

}


