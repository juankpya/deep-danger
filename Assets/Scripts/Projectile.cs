using UnityEngine;
using System.Collections;

// Port 2026: un proyectil que esta explotando ya no recibe mas impactos.
public class Projectile : MonoBehaviour
{

	public float damage = 100f;
    public float health = 100f;
    public AudioClip Explosion;

    Animator animator_ref;
    bool muerto;

    public float GetDamage()
    {
        return damage;
    }

	public void Hit()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (muerto) return;
        Projectile missile = collider.gameObject.GetComponent<Projectile>();
        if (missile)
        {
            health -= missile.GetDamage();
            missile.Hit();
            if (health <= 0)
            {
                muerto = true;
                foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
                animator_ref = GetComponent<Animator>();
                this.GetComponent<AudioSource>().PlayOneShot(Explosion);
                animator_ref.SetTrigger("Muerte");
            }
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
