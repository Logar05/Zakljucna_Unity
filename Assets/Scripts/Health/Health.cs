using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header ("Health")]
    [SerializeField]private float startingHealth;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;
    [Header("iFrames")]
    [SerializeField]private float iFramesDuration;
    [SerializeField]private float numberOfFlashes;
    private SpriteRenderer spriteRend;

    [Header("comps")]
    [SerializeField]private Behaviour[] components;
    private void Awake()
    {
        currentHealth = startingHealth;   
        anim = GetComponent<Animator>();
        spriteRend=GetComponent<SpriteRenderer>();
    }
    public void TakeDamage(float _damage)
    { 
    currentHealth=Mathf.Clamp(currentHealth - _damage,0, startingHealth);
        if (currentHealth > 0)
        {
            //igralec poškodovan
            anim.SetTrigger("Hurt");
            //iframes
            StartCoroutine(Invulnerability());
        }
        else
        {
            //Igralec mrtev
            if (!dead)
            {
                

                //Igralec
               /* if (GetComponent<PlayerMovement>() != null)
                {
                    GetComponent<PlayerMovement>().enabled = false;
                }
                //enemy
                if (GetComponentInParent<EnemyPatrol>() != null)            //preverjamo, da ne pride do NullPointerException
                {
                    GetComponentInParent<EnemyPatrol>().enabled = false;
                }
                if (GetComponent<MeleeEnemy>() != null)
                {
                    GetComponent<MeleeEnemy>().enabled = false;
                }*/
                foreach (Behaviour component in components) 
                {
                    component.enabled = false;  
                }

                anim.SetBool("Grounded", true);     
                anim.SetTrigger("Die");
                dead = true;
            }
            }
    }
        

    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }
    private IEnumerator Invulnerability() 
    {
        Physics2D.IgnoreLayerCollision(8,9, true);
        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = new Color(1,0,0, 0.5f);
            yield return new WaitForSeconds(iFramesDuration/(numberOfFlashes *2));
            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));

        }
        Physics2D.IgnoreLayerCollision(8, 9, false);
    }
    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
    public void Respawn()
    {
        
        AddHealth(startingHealth);
        anim.ResetTrigger("Die");
        anim.Play("idle");
        StartCoroutine(Invulnerability());
        dead = false;
        foreach (Behaviour component in components)
        {
            component.enabled = true;
        }
    }
}
