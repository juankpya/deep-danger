using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour {

    public float velocidad = 1f;
	
	// Update is called once per frame
	void Update () {
        transform.position += Vector3.right * velocidad * Time.deltaTime;
    }
}
