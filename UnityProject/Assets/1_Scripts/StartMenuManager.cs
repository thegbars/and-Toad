using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class StartMenuManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject StartMenu;
    public GameObject FirstFrameCamera;
    public GameObject NextFrameCamera;
    

    private IEnumerator FrameOne()
    {
        yield return new WaitForSeconds(3f);
        StartCoroutine(FrameTwo());
    }   
    private IEnumerator FrameTwo()
    {
        NextFrameCamera.SetActive(true);
        FirstFrameCamera.SetActive(false);
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("Level1");
    }
    
    
    public void HideStartMenu()
    {
        StartMenu.SetActive(false);
    }
    public void PlayGame()
    {
        HideStartMenu();
        StartCoroutine(FrameOne());
      
    }
  


}
