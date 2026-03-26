// Reference: https://www.youtube.com/watch?v=itcRjAjxccE 

using UnityEngine;

public class YSort : MonoBehaviour
{

    void FixedUpdate()
    {
        var spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = -(int) (transform.position.y * 100);
    }

}
