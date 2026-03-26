using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.Splines;
using System;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;


    [Header("Toad")]
    public int lives = 3;
    // Hide debt is essentially a producer/consumer solution for overlapping hiding zones
    // Entering a hiding zone increments the debt while leaving decrements it
    public int hideDebt = 0;
    // Hide debt is checked in update() in order to keep this bool consistent
    public bool isHidden = false;
    public GameObject player;

    [Header("Hawk")]
    public float hawkAttackStart = 10f;
    public float hawkWarningDelay = 10f;
    public float hawkAttackDelay = 10f;
    public GameObject hawkObject;
    public GameObject hawkPath;
    public GameObject hawkShadow;
    
    public float hawkSpeed;
    public Rigidbody2D rb;
    public bool hasToad = false;
    
    Rigidbody2D hawkRigidbody;
    
    [Header("Hunger")]
    public float HungerValue = 100.0f;
    public float passiveHungerLoss = 0.01f;
    public GameObject hungerBar; 
    

    private void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        hawkRigidbody = hawkObject.GetComponent<Rigidbody2D>();
        InvokeRepeating("HawkAttack", hawkAttackStart, (2 * hawkWarningDelay) + hawkAttackDelay);
    }

    public void Update()
    {
        isHidden = hideDebt > 0;   
    }

    public void FixedUpdate()
    {
        if (HungerValue > 0)
        {
            HungerValue -= passiveHungerLoss;
        }

        // Hunger Stage 1: Full
        if (HungerValue > 90)
        {
            // Set toad speed to 0.3
            player.GetComponent<ToadController>().movementSpeed = 0.15f;
        }
        // Hunger Stage 2: Hungry 
        else if (HungerValue > 40)
        {
            // Set toad speed to 0.1
            player.GetComponent<ToadController>().movementSpeed = 0.1f;
        }
        // Hunger Stage 3: Starving
        else if (HungerValue > 0)
        {
            // Set toad speed to 0.05
            player.GetComponent<ToadController>().movementSpeed = 0.05f;
        }
        // Hunger Stage 4: Dead
        else if (HungerValue <= 0)
        {
            // Use PlayerDie in ToadController
            StartCoroutine(player.GetComponent<ToadController>().PlayerDie());
        }

        // Send update x scale on hunger bar
        hungerBar.GetComponent<RectTransform>().localScale = new Vector3(HungerValue / 100, 1, 1);
    }

    public void HawkAttack(){
        StartCoroutine(HawkRoutine());
    }

    IEnumerator HawkRoutine()
    {
        Debug.Log("Hawk is attacking!");

        // Warning Flash Stage 1: Hawk Shadow going right

        // Flip hawk shadow sprite
        hawkShadow.GetComponent<SpriteRenderer>().flipX = true;

        // Place hawk shadow at left side of camera
        Vector3 shadow1SpawnPos = Camera.main.transform.position - new Vector3(15f, 0f, 0f);
        hawkShadow.transform.position = new Vector3(shadow1SpawnPos.x, 0, 0);
        hawkShadow.GetComponent<Rigidbody2D>().linearVelocityX = 60f * (1/hawkWarningDelay);

        // Play hawk sound
        AudioManager.instance.PlaySound("HawkScreech");

        while (PauseMenu.instance.isPaused)
            yield return null;
      

        yield return new WaitForSeconds(hawkWarningDelay);



        // Warning Flash Stage 2: Hawk Shadow going left.
        // Flip hawk shadow sprite
        hawkShadow.GetComponent<SpriteRenderer>().flipX = false;

        // Place hawk shadow at right side of camera
        Vector3 shadow2SpawnPos = Camera.main.transform.position + new Vector3(15f, 0f, 0f);
        hawkShadow.transform.position = new Vector3(shadow2SpawnPos.x, 0, 0);
        hawkShadow.GetComponent<Rigidbody2D>().linearVelocityX = -(60f * (1/hawkWarningDelay));

        // Play hawk sound
        AudioManager.instance.PlaySound("HawkScreech");

        while (PauseMenu.instance.isPaused)
            yield return null;

        yield return new WaitForSeconds(hawkWarningDelay);


        // Place hawk at left side of camera

        // Check if player is hit
        if (isHidden)
        {
            Debug.Log("Hawk missed!");

            // Disable hawk collider
            hawkObject.GetComponent<Collider2D>().enabled = false;

            // Spawn hawk at left side of camera
            Vector3 SpawnPos = Camera.main.transform.position - new Vector3(15f, 0f, 0f);
            hawkObject.transform.position = new Vector3(SpawnPos.x, 0, 0);

            Debug.Log(SpawnPos);

            // Move hawk to the right side of the camera
            hawkRigidbody.linearVelocityX = hawkSpeed * 10f;

            AudioManager.instance.PlaySound("PianoStab");
        }
        else
        {
            Debug.Log("Hawk hit the player!");

            // Disable hawk collider
            hawkObject.GetComponent<Collider2D>().enabled = true;

            //Move hawk to player
            Vector3 SpawnPos = Camera.main.transform.position - new Vector3(15f, 0f, 0f);
            hawkObject.transform.position = new Vector3(SpawnPos.x, SpawnPos.y, 0);

            Debug.Log(SpawnPos);

            float xSpeed = (player.transform.position.x - hawkObject.transform.position.x) * hawkSpeed;
            float ySpeed = (player.transform.position.y - hawkObject.transform.position.y) * hawkSpeed;
            hawkRigidbody.linearVelocity = new Vector2(xSpeed, ySpeed);

            AudioManager.instance.PlaySound("PianoStab");

            //if (hasToad == true) ;
            //{
            //    hawkObject.GetComponent<Animator>().SetBool("hasToad", hasToad);
            //}


            //Wait until player hit then update hawk animation
        }
    }
    public void GameVictory()
    {
        StartCoroutine(GoToFinalScene());

    }
    private IEnumerator GoToFinalScene()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("FlowerWreath");
    }
}
