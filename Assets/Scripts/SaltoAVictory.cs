using UnityEngine;
using UnityEngine.SceneManagement;

// Base final. Port 2026: un torpedo, un laser o un enemigo que tocaba la base tambien daba la victoria.
public class SaltoAVictory : MonoBehaviour {

    bool activado;

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (activado || !VictoryFilter.Cuenta(collider)) return;
        activado = true;
        SceneManager.LoadScene("Victoria");
    }
}
