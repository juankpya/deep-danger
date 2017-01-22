using UnityEngine;
using System.Collections;

public class Victory : MonoBehaviour {

    private int contador = 0;
    public Animator aparecerVictory;
    public AudioClip Victoria;
    AudioSource audio_ref;


    void OnTriggerEnter2D(Collider2D collider)
    {

        audio_ref = gameObject.AddComponent<AudioSource>();
        playSound(Victoria);
        contador++;
        aparecerVictory.SetBool("aparecerVic", true);
    }
    void playSound(AudioClip clip)
    {
        audio_ref.PlayOneShot(clip);
    }
}
