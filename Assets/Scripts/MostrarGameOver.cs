using UnityEngine;
using System.Collections;

// Port 2026: el AudioSource se crea una sola vez.
public class MostrarGameOver : MonoBehaviour {
    private int contador = 0;
    public Animator aparecerGameOver;
    public AudioClip GameOver;
    AudioSource audio_ref;

    void mostrar()
    {
        if (contador == 0)
        {
            playSound(GameOver);
            contador++;
            aparecerGameOver.SetBool("aparecer", true);

        }
    }
    void playSound(AudioClip clip)
    {
        if (audio_ref == null) audio_ref = gameObject.AddComponent<AudioSource>();
        audio_ref.PlayOneShot(clip);
    }
}
