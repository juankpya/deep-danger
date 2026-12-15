using UnityEngine;

// Port 2026: solo se activa una vez, ignora torpedos y enemigos y crea el AudioSource una sola vez.
public class Victory : MonoBehaviour {

    private int contador = 0;
    public Animator aparecerVictory;
    public AudioClip Victoria;
    AudioSource audio_ref;


    void OnTriggerEnter2D(Collider2D collider)
    {
        if (contador > 0 || !VictoryFilter.Cuenta(collider)) return;
        if (audio_ref == null) audio_ref = gameObject.AddComponent<AudioSource>();
        audio_ref.PlayOneShot(Victoria);
        contador++;
        aparecerVictory.SetBool("aparecerVic", true);
    }
}
