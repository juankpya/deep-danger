using UnityEngine;
using System.Collections;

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
            audio_ref = gameObject.AddComponent<AudioSource>();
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
        audio_ref.PlayOneShot(clip);
    }
}

