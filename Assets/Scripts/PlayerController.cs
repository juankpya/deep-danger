using UnityEngine;

// Submarino del jugador. Cambios del port 2026 (los campos de la jam no cambian, para no romper el prefab):
//  - Un solo jugador: en la jam una persona movia y disparaba y otra lanzaba el sonar con Q.
//    Ahora hay un pulso de sonar automatico cada pocos segundos y teclas alternativas
//    (WASD + J/K) para jugar con las dos manos.
//  - 3 s de invulnerabilidad al empezar (el submarino parpadea): antes un enemigo invisible
//    embestia al jugador a los 2-4 s de empezar.
//  - Tras morir ya no se puede disparar.
//  - Sin dependencia de CrossPlatformInput (Standard Assets antiguos, no compilan en Unity 6).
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

    // Port 2026: modo un jugador.
    public float invulnerabilidadInicial = 3f;
    public bool sonarAutomatico = true;
    public float intervaloSonarAutomatico = 4f;
    [Range(0f, 1f)] public float volumenSonarAutomatico = 0.4f;

    Transform _transform;
    Rigidbody2D _rigidbody;
    Animator animator_ref;
    SpriteRenderer _sprite;
    AudioSource _audio;
    float _inicio;
    float _proximoDisparo;
    float _proximoSonarAuto;
    bool _muerto;

    public bool Invulnerable
    {
        get { return Time.time - _inicio < invulnerabilidadInicial; }
    }

    static bool TeclaDisparo()
    {
        return Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.J);
    }

    static bool TeclaSonar()
    {
        return Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.K);
    }

    void Awake()
    {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _sprite = GetComponent<SpriteRenderer>();
        _audio = GetComponent<AudioSource>();
        if (_rigidbody == null) // if Rigidbody is missing
            Debug.LogError("Rigidbody2D component missing from this gameobject");
    }

    void Start()
    {
        _inicio = Time.time;
        _proximoSonarAuto = Time.time + 0.3f; // primer pulso nada mas empezar
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        ComprobarPeligro(collider);
    }

    // Si al acabar la invulnerabilidad sigue tocando un peligro, tambien cuenta.
    void OnTriggerStay2D(Collider2D collider)
    {
        ComprobarPeligro(collider);
    }

    void ComprobarPeligro(Collider2D collider)
    {
        if (_muerto || Invulnerable) return;
        if (!collider.gameObject.CompareTag("Hazard")) return;

        _muerto = true;
        FreezeMotion();
        animator_ref = GetComponent<Animator>();
        if (_audio != null) _audio.PlayOneShot(Explosion);
        if (animator_ref != null) animator_ref.SetTrigger("Muerte");
    }

	void Die()
    {
        Destroy(gameObject);
    }

    void Fire()
    {
        if (!playerCanMove) return;
        if (beam == null)
        {
            if (_audio != null) _audio.PlayOneShot(Disparo_Misil);
            Vector3 offset = new Vector3(1, 0, 0);
            beam = Instantiate(laser, transform.position + offset, Quaternion.identity) as GameObject;
            beam.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(projectileSpeed, 0);
        }
    }

    void ShootWaves(float volumen)
    {
        if (_audio != null) _audio.PlayOneShot(Disparo_Sonda, volumen);
        Vector3 offset = new Vector3(1, 0, 0);
        GameObject Onda = Instantiate(Wave, transform.position + offset, Quaternion.identity) as GameObject;
        Onda.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(projectileSpeed, 0);
    }

    void CambiarSonar(Sprite s)
    {
        if (Sonar != null) Sonar.GetComponent<SpriteRenderer>().sprite = s;
    }

    void Update () {
        if (Recarga != null)
            Recarga.GetComponent<SpriteRenderer>().sprite = beam == null ? torpedoDesactivado : torpedoActivado;

        // Parpadeo mientras dura la invulnerabilidad inicial.
        if (_sprite != null)
        {
            var c = _sprite.color;
            c.a = (Invulnerable && !_muerto && Mathf.FloorToInt(Time.time * 10f) % 2 == 0) ? 0.35f : 1f;
            _sprite.color = c;
        }

        if (!playerCanMove) return;

        if (TeclaDisparo() && Time.time >= _proximoDisparo)
        {
            Fire();
            _proximoDisparo = Time.time + projectileRepeatRate;
        }

        _vx = Input.GetAxisRaw("Horizontal");
        _vy = Input.GetAxisRaw("Vertical");
        _rigidbody.linearVelocity = new Vector2(_vx * speed, _vy * speed);

        timeLeft -= Time.deltaTime;
        if (municion == 3 && timeLeft <= 0)
        {
            CambiarSonar(green);
        }

        if (TeclaSonar() && timeLeft <= 0)
        {
            ShootWaves(1f);
            municion--;
            if (municion == 2)
            {
                CambiarSonar(yellow);
            }
            if (municion == 1)
            {
                CambiarSonar(orange);
            }
            if (municion == 0)
            {
                CambiarSonar(red);
                timeLeft = countdown;
                municion = 3;
            }
        }

        // Sonar automatico: no gasta cargas del sonar manual.
        if (sonarAutomatico && Time.time >= _proximoSonarAuto)
        {
            ShootWaves(volumenSonarAutomatico);
            _proximoSonarAuto = Time.time + intervaloSonarAutomatico;
        }
    }

    void FreezeMotion()
    {
        playerCanMove = false;
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
    }

}
