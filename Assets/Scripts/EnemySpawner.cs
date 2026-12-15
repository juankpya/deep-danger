using UnityEngine;
using System.Collections;

// No se usa en ninguna escena de la jam. Port 2026: los limites se calculan respecto a la
// camara en cada fotograma, porque la camara avanza sola y la formacion se quedaba atras.
public class EnemySpawner : MonoBehaviour {

    public Object enemyPrefab;
    public float width = 10f;
    public float height = 5f;
    private bool movingRight = true;
    public float speed = 5f;
    private float xmax;
    private float xmin;


    void Start () {
        foreach (Transform child in transform)
        {
            //Crea un game object del prefab puesto en public y lo hace hijo del gameobject en el que esta este script
            GameObject Enemy = Instantiate(enemyPrefab, child.transform.position, Quaternion.identity) as GameObject;
            Enemy.transform.parent = child;
        }
	}

    void CalcularLimites()
    {
        var cam = Camera.main;
        if (cam == null) return;
        float distanceToCamera = transform.position.z - cam.transform.position.z;
        xmin = cam.ViewportToWorldPoint(new Vector3(0, 0, distanceToCamera)).x;
        xmax = cam.ViewportToWorldPoint(new Vector3(1, 0, distanceToCamera)).x;
    }

	public void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position,new Vector3(width,height,0));
    }

	void Update () {
        CalcularLimites();
        if (movingRight)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }
        float rightEdgeOfFormation = transform.position.x +  (0.5f * width);
        float leftEdgeOfFormation = transform.position.x - (0.5f * width);
        if (leftEdgeOfFormation < xmin )
        {
            movingRight = true;
        }else if (rightEdgeOfFormation > xmax)
        {
            movingRight = false;
        }
    }
}
