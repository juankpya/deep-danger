using UnityEngine;

// Onda del sonar: muestra lo que toca.
// Port 2026: no falla con objetos sin SpriteRenderer y, para jugar solo, lo revelado sigue
// visible un momento despues de que pase la onda (antes desaparecia al instante).
public class Visible : MonoBehaviour {

    public float segundosVisible = 1.5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        SonarReveal.Mostrar(other.gameObject);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        SonarReveal.OcultarTras(other.gameObject, segundosVisible);
    }

}
