using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CargaActivated : MonoBehaviour {

    public float velocidad = 1f;
    public float health = 150f;
    bool contact = false;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Activador"))
        {
            contact = true;
        }
        Projectile missile = collision.gameObject.GetComponent<Projectile>();
        if (missile)
        {
            health -= missile.GetDamage();
            missile.Hit();
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }


    private void Update()
    {
        if(contact == true)
        {
            transform.position += Vector3.down * velocidad * Time.deltaTime;
        }
    }
}
