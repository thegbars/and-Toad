using System;
using System.Collections;
using UnityEngine;

public class ToadController : MonoBehaviour
{
    public float movementSpeed;
    private bool isWalking;    
    public Rigidbody2D rb;

    [Header("Tongue")]
    public GameObject tongue;
    public bool inFlyZone = false;
    public bool isEating = false;
    private GameObject currentFly;
    private Vector3 OriginalTongueScale;
    public float TongueSpeed = 5f;

    [Header("Flies Management")]

    public GameObject flyParent;
    private void Start()
    {
        // Store original tongue properties for use in extension
        OriginalTongueScale = tongue.transform.localScale;
    }

    void FixedUpdate()
    {
        if (PauseMenu.instance.isPaused)
        {
            isWalking = false;
            return;
        }
       

        isWalking = false;

        if(!isEating && Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(new Vector3(movementSpeed, 0f, 0f));
            isWalking = true;

            // Flip sprite right if moving right
            GetComponent<SpriteRenderer>().flipX = false;

            // Flip tongue as well
            //tongue.GetComponent<SpriteRenderer>().flipX = false;
        }

        if(!isEating && Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(new Vector3(-movementSpeed, 0f, 0f));
            isWalking = true;

            // Flip sprite left if moving left
            GetComponent<SpriteRenderer>().flipX = true;

            // Flip tongue as well
            //tongue.GetComponent<SpriteRenderer>().flipX = true;
        }

        if(!isEating && Input.GetKey(KeyCode.UpArrow) && transform.position.y < 5f)
        {
            transform.Translate(new Vector3(0f, movementSpeed, 0f));
            isWalking = true;
        }

        if(!isEating && Input.GetKey(KeyCode.DownArrow) && transform.position.y > -5f)
        {
            transform.Translate(new Vector3(0f, -movementSpeed, 0f));
            isWalking = true;
        }

        if( inFlyZone && 
            Input.GetKey(KeyCode.Space)
            && !isEating)
        {
            StartCoroutine(EatFly());
        }
        

        // Update animator
        GetComponent<Animator>().SetBool("walking", isWalking);
    }

    public IEnumerator PlayerDie()
    {
        
        GetComponent<Collider2D>().enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;

        yield return new WaitForSeconds(4f);

        transform.position = Vector2.zero;
        

        GetComponent<Collider2D>().enabled = true;
        GetComponent<SpriteRenderer>().enabled = true;

        // Update GameManager variable
        GameManager.instance.hasToad = false;
        
        // Update Hawk animation
        GameManager.instance.hawkObject.GetComponent<Animator>().SetBool("hasToad", GameManager.instance.hasToad);
        GameManager.instance.HungerValue = 75f;

        // For each fly in flyParent, set active
        foreach(Transform fly in flyParent.transform)
        {
            fly.gameObject.SetActive(true);
        }

    }

    private IEnumerator EatFly()
    {
        
        Debug.Log("Eating Fly Started");

        isEating = true;

        // Get normalized vec of toad to tongue
        Vector3 flyDirection = (currentFly.transform.position - tongue.transform.position).normalized;

        // If the fly is behind you, flip sprite
        if(flyDirection.x < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }

        // Activate tongue obj
        tongue.SetActive(true);

        // Orient tongue so its forward is towards the fly
        
        tongue.transform.right = flyDirection;

        // Calculate distance to fly
        float distanceToFly = Vector3.Distance(tongue.transform.position, currentFly.transform.position) * 5f;
        
        Debug.Log("Distance to Fly: " + distanceToFly);
        Debug.Log("Extending Tongue");

        AudioManager.instance.PlaySound("TongueStickOut");

  
        float currentDistance = OriginalTongueScale.x;
        while(currentDistance < distanceToFly)
        {
            currentDistance += TongueSpeed * Time.deltaTime ;
            tongue.transform.localScale = new Vector3(currentDistance / OriginalTongueScale.x, 1f, 0f);

            if(currentDistance >= distanceToFly)
            {
                // Eat the Fly
                currentFly.SetActive(false);
                GameManager.instance.HungerValue = 100f;
            }

            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        Debug.Log("Retracting Tongue");
        while(currentDistance > OriginalTongueScale.x)
        {
            currentDistance -= TongueSpeed * Time.deltaTime;
            tongue.transform.localScale = new Vector3(currentDistance, OriginalTongueScale.y, 1f);

            yield return null;
        }


        isEating = false;
        tongue.SetActive(false);



        yield return null;
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Hawk"))
        {            
            // Update GameManager variable
            GameManager.instance.hasToad = true;
           
            // Update Hawk animation
            GameManager.instance.hawkObject.GetComponent<Animator>().SetBool("hasToad", GameManager.instance.hasToad);

            StartCoroutine(PlayerDie());
        }

        if (collider.CompareTag("FlyZone"))
        {
            inFlyZone = true;

            // Set current fly to the zone's parent
            currentFly = collider.transform.parent.gameObject;

            // Enable sprite renderer of cursor
            currentFly.transform.GetChild(1).GetComponent<SpriteRenderer>().enabled = true;
            AudioManager.instance.PlaySound("LockOn");

        }
    }

    public void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("FlyZone"))
        {
            inFlyZone = false;

            // Disable sprite renderer of cursor
            if(currentFly != null) currentFly.transform.GetChild(1).GetComponent<SpriteRenderer>().enabled = false;

            // Set current fly to null
            currentFly = null;
        }
    }
}
