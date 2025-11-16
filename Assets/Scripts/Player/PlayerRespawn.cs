using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Transform currentCheckpoint;
    private Health playerHealth;
    private UIManager uiManager;


    private void Awake()
    {

        uiManager=FindObjectOfType<UIManager>();
        playerHealth = GetComponent<Health>();
    }

    public void RespawnCheck() 
    {
        if (currentCheckpoint == null)
        {
            //game over ekran
            uiManager.GameOver();
            return;
        }
        playerHealth.Respawn();
        transform.position = currentCheckpoint.position;
        

        Camera.main.GetComponent<CameraController>().MoveTONewRoom(currentCheckpoint.parent);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "checkpoint")
        {
            currentCheckpoint = collision.transform;

            collision.GetComponent<Collider2D>().enabled = false;
            collision.GetComponent<Animator>().SetTrigger("appear");
        }
    }
}
