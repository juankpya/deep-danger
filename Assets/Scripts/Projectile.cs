using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{

	public float damage = 100f;
    public float health = 100f;
    public AudioClip Explosion;

    Animator animator_ref;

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
        Projectile missile = collider.gameObject.GetComponent<Projectile>();
        if (missile)
        {
            health -= missile.GetDamage();
            missile.Hit();
            if (health <= 0)
            {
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
