using UnityEngine;

public class BalaEnemiga : MonoBehaviour
{
    [Header("Configuración de la Bala")]
    public int Daño = 5;
    [SerializeField] private float velocidadBala = 15f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private LayerMask capasDeImpacto; // Selecciona Paredes y Player en el Inspector

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Solo aplica velocidad por defecto si el spawner (ej. el Jefe) no le dio una ya
        if (rb != null && rb.linearVelocity == Vector3.zero)
        {
            rb.linearVelocity = transform.forward * velocidadBala;
        }

        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision other)
    {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(Daño);
            Destroy(gameObject);
            return;
        }

        if (((1 << other.gameObject.layer) & capasDeImpacto) != 0)
        {
            Destroy(gameObject);
        }
    }
}