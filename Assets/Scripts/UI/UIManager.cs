using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class UIManager : MonoBehaviour
{
   [SerializeField] private GameObject gameOverScreen;
    private Transform currentCheckpoint;


    [SerializeField]
    private void Awake()
    {
        gameOverScreen.SetActive(false);
    }
    #region GAMEOVER
    public void GameOver()
    { 
        gameOverScreen.SetActive(true);
        
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex) ; //st trenutnega levela
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0); 
    }
    public void Quit()
    {
       Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //game quit v unity-u
#endif
    }
    #endregion


    #region pause
    private void PauseGame(bool status)
    { 
        
    }
    #endregion
}
