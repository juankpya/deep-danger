using UnityEngine;
using System.Collections;

public class SaltoAVictory : MonoBehaviour {

    void OnTriggerEnter2D(Collider2D collider)
    {
        Application.LoadLevel("Victoria");
    }
}

