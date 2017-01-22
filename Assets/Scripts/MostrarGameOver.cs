using UnityEngine;
using System.Collections;

public class MostrarGameOver : MonoBehaviour {
    private int contador = 0;
    public Animator aparecerGameOver;
    public AudioClip GameOver;
    AudioSource audio_ref;
    // Use this for initialization
    void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}
    void mostrar()
    {
        if (contador == 0)
        {
            audio_ref = gameObject.AddComponent<AudioSource>();
            playSound(GameOver);
            contador++;
            aparecerGameOver.SetBool("aparecer", true);

        }
    }
    void playSound(AudioClip clip)
    {
        audio_ref.PlayOneShot(clip);
    }
}
