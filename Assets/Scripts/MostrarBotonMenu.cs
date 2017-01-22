using UnityEngine;
using System.Collections;

public class MostrarBotonMenu : MonoBehaviour {
    private int contador = 0;
    public Animator aparecerBotonMenu;
   

   
    void mostrar()
    {
        if (contador == 0)
        {
            contador++;
            aparecerBotonMenu.SetBool("aparecer1", true);

        }
    }
}
