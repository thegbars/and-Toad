using UnityEngine;

public class HideController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collider)
    {
        // is this the player?
        if(collider.gameObject.CompareTag("Player")){
            //Print to console
            Debug.Log("Player entered hiding zone");
            GameManager.instance.hideDebt++;
        }
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        // is this the player?
        if(collider.gameObject.CompareTag("Player")){
            //Print to console
            Debug.Log("Player left hiding zone");
            GameManager.instance.hideDebt--;
        }
    }
}
