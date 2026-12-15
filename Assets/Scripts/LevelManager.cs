using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Port 2026:
//  - SceneManager.LoadScene en lugar de Application.LoadLevel (obsoleto).
//  - Una vez, al pulsar "Menu" en el Game Over, el juego se cerro: la misma pulsacion acabo
//    tambien en "EXIT GAME" del menu. Ahora se ignoran cargas y salidas durante 0,75 s
//    despues de cambiar de escena.
//  - En navegador no hay ventana que cerrar: el boton de salir se oculta.
public class LevelManager : MonoBehaviour {

	const float Margen = 0.75f;
	static float ultimoCambio = -10f;

	static bool EsWeb
	{
		get { return Application.platform == RuntimePlatform.WebGLPlayer; }
	}

	void Start ()
	{
		if (EsWeb) OcultarBotonesSalir ();
	}

	public void LoadLevel(string name){
		if (Time.unscaledTime - ultimoCambio < Margen) return;
		ultimoCambio = Time.unscaledTime;
		Debug.Log ("New Level load: " + name);
		SceneManager.LoadScene (name);
	}

	public void QuitRequest(){
		if (Time.unscaledTime - ultimoCambio < Margen) return;
		if (EsWeb) return;
		Debug.Log ("Quit requested");
		Application.Quit ();
	}

	static void OcultarBotonesSalir ()
	{
		foreach (var boton in FindObjectsByType<Button> (FindObjectsSortMode.None))
		{
			for (int i = 0; i < boton.onClick.GetPersistentEventCount (); i++)
			{
				if (boton.onClick.GetPersistentMethodName (i) == "QuitRequest")
				{
					boton.gameObject.SetActive (false);
					break;
				}
			}
		}
	}

}
