using UnityEngine;
using System.Collections;

public class Visible : MonoBehaviour {

    void OnTriggerEnter2D(Collider2D other)
    {
         other.GetComponent<SpriteRenderer>().enabled = true; 
    }

    void OnTriggerExit2D(Collider2D other)
    {
        other.GetComponent<SpriteRenderer>().enabled = false;
    }

}
