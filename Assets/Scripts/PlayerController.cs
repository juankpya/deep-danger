using UnityEngine;
using System.Collections;
using UnityStandardAssets.CrossPlatformInput;

public class PlayerController : MonoBehaviour
{
    public GameObject Wave;
    public GameObject laser;
    public AudioClip Disparo_Misil;
    public AudioClip Disparo_Sonda;
    public AudioClip Explosion;
    public float projectileSpeed = 10;
	public float projectileRepeatRate = 0.5f;
    public float speed = 1.0f;
    public float padding = 1f;
    public float health = 200;
    private GameObject beam;
    public GameObject Recarga;
    public Sprite torpedoDesactivado;
    public Sprite torpedoActivado;
    public bool playerCanMove = true;
    float _vx;
    float _vy;

    float timeLeft = 0;
    public float countdown = 3;
    public int municion = 3;
    public Sprite green;
    public Sprite yellow;
    public Sprite orange;
    public Sprite red;
    public GameObject Sonar;

    Transform _transform;
    Rigidbody2D _rigidbody;
    Animator animator_ref;
    

    /*float xmin = -5;
    float xmax = 5;
    float ymin = -5;
    float ymax = 5;*/

    void OnTriggerEnter2D(Collider2D collider)
    {
        /*Projectile missile = collider.gameObject.GetComponent<Projectile>();
               if (missile)
        {
            health -= missile.GetDamage();
            missile.Hit();
                       if (health <= 0)
            {
                Die();
                           }
                   }*/

        if (collider.gameObject.CompareTag("Hazard"))
        {
            FreezeMotion();
            animator_ref = GetComponent<Animator>();
            this.GetComponent<AudioSource>().PlayOneShot(Explosion);
            animator_ref.SetTrigger("Muerte");
        }
           }
	
	void Die()
    {   
        Destroy(gameObject);
           }
	
    void Awake()
    {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        if (_rigidbody == null) // if Rigidbody is missing
            Debug.LogError("Rigidbody2D component missing from this gameobject");

    }

    void Fire()
    {
        if (beam == null)
        {
            this.GetComponent<AudioSource>().PlayOneShot(Disparo_Misil);
            Vector3 offset = new Vector3(1, 0, 0);
            beam = Instantiate(laser, transform.position + offset, Quaternion.identity) as GameObject;
            beam.GetComponent<Rigidbody2D>().velocity = new Vector3(projectileSpeed, 0, 0);
        }
           }
    void ShootWaves()
    {
        this.GetComponent<AudioSource>().PlayOneShot(Disparo_Sonda);
        Vector3 offset = new Vector3(1, 0, 0);
        GameObject Onda = Instantiate(Wave, transform.position + offset, Quaternion.identity) as GameObject;
        Onda.GetComponent<Rigidbody2D>().velocity = new Vector3(projectileSpeed, 0, 0);
    }
    // Update is called once per frame
    void Update () {
        if (beam == null)
        {
            Recarga.GetComponent<SpriteRenderer>().sprite = torpedoDesactivado;
        }else
        {
            Recarga.GetComponent<SpriteRenderer>().sprite = torpedoActivado;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            InvokeRepeating("Fire", 0.0001f, projectileRepeatRate);
                   }
               if (Input.GetKeyUp(KeyCode.Space))
        {
            CancelInvoke("Fire");
                  }
        if (playerCanMove)
        {
            _vx = CrossPlatformInputManager.GetAxisRaw("Horizontal");
            _vy = CrossPlatformInputManager.GetAxisRaw("Vertical");
            _rigidbody.velocity = new Vector2(_vx * speed, _vy * speed);


            timeLeft -= Time.deltaTime;
            if (municion == 3 && timeLeft <= 0)
            {
                Sonar.GetComponent<SpriteRenderer>().sprite = green;
            }

            if (Input.GetKeyDown(KeyCode.Q) && timeLeft <= 0)
            {
                Invoke("ShootWaves", 0.0001f);
                municion--;
                if (municion == 2)
                {
                    Sonar.GetComponent<SpriteRenderer>().sprite = yellow;
                }
                if (municion == 1)
                {
                    Sonar.GetComponent<SpriteRenderer>().sprite = orange;
                }
                if (municion == 0)
                {
                    Sonar.GetComponent<SpriteRenderer>().sprite = red;
                    timeLeft = countdown;


                    municion = 3;
                }

            }
            if (Input.GetKeyUp(KeyCode.Q))
            {
                CancelInvoke("ShootWaves");
            }
        }
     
    }

    void FreezeMotion()
    {
        playerCanMove = false;
        _rigidbody.isKinematic = true;
    }

}

