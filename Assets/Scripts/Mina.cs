using UnityEngine;
using System.Collections;

// Port 2026: el AudioSource se crea una sola vez (antes se anadia uno nuevo en cada impacto).
public class Mina : MonoBehaviour
{
    public float health = 150f;
    public AudioClip Explosion;
    AudioSource audio_ref;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Projectile missile = collision.gameObject.GetComponent<Projectile>();
        if (missile)
        {
            playSound(Explosion);
            health -= missile.GetDamage();
            missile.Hit();
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
    void playSound(AudioClip clip)
    {
        if (audio_ref == null) audio_ref = gameObject.AddComponent<AudioSource>();
        audio_ref.PlayOneShot(clip);
    }
}
