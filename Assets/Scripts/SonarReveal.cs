using UnityEngine;

// Port 2026: oculta un objeto revelado por el sonar pasado un tiempo.
public class SonarReveal : MonoBehaviour
{
    SpriteRenderer sprite;
    float ocultarEn;

    public static void Mostrar(GameObject objetivo)
    {
        var sr = objetivo.GetComponent<SpriteRenderer>();
        if (sr == null) return;
        sr.enabled = true;
        var reveal = objetivo.GetComponent<SonarReveal>();
        if (reveal != null) reveal.enabled = false; // cancela una ocultacion pendiente
    }

    public static void OcultarTras(GameObject objetivo, float segundos)
    {
        if (objetivo == null) return;
        var sr = objetivo.GetComponent<SpriteRenderer>();
        if (sr == null) return;
        var reveal = objetivo.GetComponent<SonarReveal>();
        if (reveal == null) reveal = objetivo.AddComponent<SonarReveal>();
        reveal.sprite = sr;
        reveal.ocultarEn = Time.time + segundos;
        reveal.enabled = true;
    }

    void Update()
    {
        if (Time.time < ocultarEn) return;
        if (sprite != null) sprite.enabled = false;
        enabled = false;
    }
}
