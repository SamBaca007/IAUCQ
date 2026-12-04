using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float Speed = 5f;

    [Header("Configuración de Dash")]
    public float dashSpeed = 18f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1.2f;
    public bool invulnerableDuranteDash = true;

    [Header("Configuración de Combate")]
    public int hp = 50;
    public GameObject balaPrefab;
    public Transform puntoDeDisparo;
    public float velocidadBala = 15f;
    public Slider barraDeVida;
    public TMP_Text textoHP;
    private int maxHp;

    [Header("Configuración de Controles")]
    public KeyCode teclaDisparo = KeyCode.Space;
    [Tooltip("0 = Clic Izquierdo, 1 = Clic Derecho, 2 = Botón central")]
    public int botonRatonDisparo = 0;
    public KeyCode teclaDash = KeyCode.LeftShift;
    [Tooltip("0 = Clic Izquierdo, 1 = Clic Derecho, 2 = Botón central")]
    public int botonRatonDash = 1;

    [Header("Audio")]
    public AudioClip shootSFX;
    public AudioClip hurtSFX;

    [Header("Animación")]
    public Animator playerAnimator;

    private Rigidbody rb;
    private Vector3 MovementDirection;
    private Vector3 dashDirection;
    private bool isDashing = false;
    private Vector3 knockbackVelocity;
    private float knockbackTimer = 0f;
    private float dashCooldownTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        maxHp = hp;

        if (barraDeVida != null)
        {
            barraDeVida.maxValue = maxHp;
            barraDeVida.value = hp;
        }
        ActualizarUI();
    }

    void Update()
    {
        if (GameFlowManager.Instance != null && GameFlowManager.Instance.IsGameEnded) return;

        // Reducir cooldown del dash
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
        }

        // 1. Leer el Input
        float movX = Input.GetAxisRaw("Horizontal");
        float movZ = Input.GetAxisRaw("Vertical");
        MovementDirection = new Vector3(movX, 0f, movZ).normalized;

        // Actualizar animación de caminar/correr
        if (playerAnimator != null)
        {
            float currentSpeed = isDashing ? 0f : MovementDirection.magnitude * Speed;
            playerAnimator.SetFloat("Speed", currentSpeed);
        }

        // Rotar al Jugador (solo si no está en medio de un dash)
        if (!isDashing && MovementDirection != Vector3.zero)
        {
            transform.forward = MovementDirection;
        }

        // 2. Activar Dash (Voltereta / Roll)
        if ((Input.GetKeyDown(teclaDash) || Input.GetMouseButtonDown(botonRatonDash))
            && !isDashing && dashCooldownTimer <= 0f)
        {
            StartCoroutine(EjecutarDash());
        }

        // 3. Disparo
        if (Input.GetKeyDown(teclaDisparo) || Input.GetMouseButtonDown(botonRatonDisparo))
        {
            Disparar();
        }
    }

    void FixedUpdate()
    {
        if (knockbackTimer > 0f)
        {
            rb.linearVelocity = new Vector3(knockbackVelocity.x, rb.linearVelocity.y, knockbackVelocity.z);
        }
        else if (isDashing)
        {
            rb.linearVelocity = new Vector3(dashDirection.x * dashSpeed, rb.linearVelocity.y, dashDirection.z * dashSpeed);
        }
        else
        {
            rb.linearVelocity = new Vector3(MovementDirection.x * Speed, rb.linearVelocity.y, MovementDirection.z * Speed);
        }
    }

    IEnumerator EjecutarDash()
    {
        isDashing = true;
        dashCooldownTimer = dashCooldown;

        // Si se está moviendo, dash en esa dirección; si está quieto, hacia adelante
        dashDirection = MovementDirection != Vector3.zero ? MovementDirection : transform.forward;
        transform.forward = dashDirection;

        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("Roll");
        }

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
    }

    void Disparar()
    {
        if (balaPrefab != null && puntoDeDisparo != null)
        {
            GameObject bala = Instantiate(balaPrefab, puntoDeDisparo.position, transform.rotation);
            AudioManager.Instance?.PlaySFX(shootSFX);

            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Shoot");
            }

            Rigidbody rbBala = bala.GetComponent<Rigidbody>();
            if (rbBala != null)
            {
                rbBala.linearVelocity = transform.forward * velocidadBala;
            }
        }
    }

    public void TakeDamage(int cantidad)
    {
        if (hp <= 0) return;
        if (isDashing && invulnerableDuranteDash) return;

        hp = Mathf.Max(0, hp - cantidad); // Evita números negativos
        Debug.Log("Jugador recibió daño. HP actual: " + hp);
        AudioManager.Instance?.PlaySFX(hurtSFX);

        if (barraDeVida != null)
        {
            ActualizarUI();
        }

        if (hp <= 0)
        {
            Debug.Log("El jugador ha muerto.");
            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Die");
            }
            GameFlowManager.Instance?.TriggerGameOver();
        }
    }

    public void ApplyKnockback(Vector3 direction, float force, float duration)
    {
        if (isDashing && invulnerableDuranteDash) return;

        direction.y = 0f;
        knockbackVelocity = direction.normalized * force;
        knockbackTimer = duration;
    }

    void ActualizarUI()
    {
        if (barraDeVida != null)
        {
            barraDeVida.value = hp;
        }

        if (textoHP != null)
        {
            textoHP.text = $"{hp} / {maxHp}";
        }
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}