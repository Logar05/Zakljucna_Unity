using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class Door : MonoBehaviour
{
    [SerializeField] private Transform previousRoom;
    [SerializeField] private Transform nextRoom;
    [SerializeField] private CameraController cam;
    [SerializeField] private bool isFinalDoor; 
    [SerializeField] private string nextSceneName; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            Vector3 movementDirection = collision.GetComponent<PlayerMovement>().GetLastMovementDirection();
            bool movingRight = movementDirection.x > 0;

            if (isFinalDoor)
            {
                LoadNextScene();
            }
            else
            {
                if (movingRight)
                {
                    cam.MoveTONewRoom(nextRoom);
                    nextRoom.GetComponent<Room>().ActivateRoom(true);
                    previousRoom.GetComponent<Room>().ActivateRoom(false);
                }
                else
                {
                    cam.MoveTONewRoom(previousRoom);
                    nextRoom.GetComponent<Room>().ActivateRoom(false);
                    previousRoom.GetComponent<Room>().ActivateRoom(true);
                }
            }
        }
    }

    private void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        Debug.Log("ZKEJ NE DELAAAAA " + nextSceneIndex);
        SceneManager.LoadScene(nextSceneIndex);
    }
}
