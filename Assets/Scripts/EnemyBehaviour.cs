using UnityEngine;
using System.Collections;

// Port 2026: un enemigo que esta muriendo deja de disparar y de recibir impactos
// (antes repetia el sonido y la animacion de muerte con cada torpedo).
public class EnemyBehaviour : MonoBehaviour {

    public GameObject projectile;
	public float projectileSpeed = 10f;
	public float health = 150f;
	public float shotsPerSecond = 0.5f;
    public AudioClip Explosion;

    Animator animator_ref;
    bool muerto;

    void Update()
    {
        if (muerto) return;
        float prob = shotsPerSecond * Time.deltaTime;
        if (Random.value < prob)
        {
            Fire();
        }
    }

	void Fire()
    {
        Vector3 offset = new Vector3(-2.0f, 0, 0);
        Vector3 firePos = transform.position + offset;
        GameObject laser = Instantiate(projectile, firePos, Quaternion.identity) as GameObject;
        laser.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-projectileSpeed, 0);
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
