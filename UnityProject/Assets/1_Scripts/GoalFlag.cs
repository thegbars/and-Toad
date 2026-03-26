using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GoalFlag : MonoBehaviour
{
    public String nextLevelName;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player reached the goal!");

            // Load the next level
            SceneManager.LoadScene(nextLevelName);
        }
    }
}
