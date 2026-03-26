using System;
using UnityEngine;

public class FlowerController : MonoBehaviour
{
    [Tooltip("Should be 0-6")]
    public int flowerId;
    void OnTriggerEnter2D(Collider2D collider)
    {
        // is this the player?
        if(collider.gameObject.CompareTag("Player")){
            //Print to console
            Debug.Log("Player collected flower");
            
            FlowerManager.instance.collectedFlowerCount++;
            FlowerManager.instance.CollectFlower(flowerId);

            AudioManager.instance.PlaySound("yay");

            gameObject.SetActive(false);
        }
    }
}
