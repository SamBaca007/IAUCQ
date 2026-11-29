using UnityEngine;

public class Bala : MonoBehaviour
{
    [Header("Configuración de la Bala")]
    public int Damage = 2;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private LayerMask capasDeImpacto; // Selecciona Paredes y Enemigos en el Inspector

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision other)
    {
        // Si choca con el Jefe, le aplica daño
        BossController boss = other.gameObject.GetComponent<BossController>();
        if (boss != null)
        {
            boss.TakeDamage(Damage);
            Destroy(gameObject);
            return;
        }

        // Si choca con cualquier capa configurada (Paredes, otros Enemigos, etc.)
        if (((1 << other.gameObject.layer) & capasDeImpacto) != 0)
        {
            Destroy(gameObject);
        }
    }
}