using UnityEngine;

// Port 2026: objetos que no deben activar la victoria al tocar la base o el disparador de victoria.
public static class VictoryFilter
{
    public static bool Cuenta(Collider2D collider)
    {
        if (collider.GetComponentInParent<Projectile>() != null) return false;
        if (collider.GetComponentInParent<EnemyBehaviour>() != null) return false;
        if (collider.GetComponentInParent<Mina>() != null) return false;
        if (collider.GetComponentInParent<CargaActivated>() != null) return false;
        return true;
    }
}
