using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(BoxCollider2D))]
public class Bullet : MonoBehaviour, IModifiable
{
    [SerializeField] private LayerMask hitMask;
    [SerializeField] private float maxLifetime = 5f;
    [SerializeField] private float skin = 0.01f;
    [SerializeField] private BulletStats stats;

    // il danno è separato dall'SO del Bullet perchè ho bisogno che il valore sia diverso (e possa cambiare) per ogni bullet (a runtime)
    [SerializeField] private int bulletDamage;


    private Vector2 _direction;
    private BoxCollider2D boxCol;
    private float lifeTimer;

  

    public void Initialize(Vector2 newDirection, float newSpeed)
    {
        _direction = newDirection.normalized;
        stats.speed = newSpeed;
        lifeTimer = 0f;
    }

    private void Awake()
    {
        boxCol = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        lifeTimer += Time.deltaTime;

        if (lifeTimer >= maxLifetime)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 movement = _direction * stats.speed * Time.deltaTime;
        float distance = movement.magnitude;

        RaycastHit2D hit = Physics2D.BoxCast(
            boxCol.bounds.center,
            boxCol.bounds.size,
            0f,
            _direction,
            distance + skin,
            hitMask
        );

        if (hit.collider != null)
        {
            if(hit.collider.CompareTag("Player"))
{
                Debug.Log("Colpito il player");
                EventBus<ProjectilePayload>.Raise("OnPlayerHit", new ProjectilePayload { projectileDamage = bulletDamage });

            }
            gameObject.SetActive(false);
            return;
        }

        transform.position += (Vector3)movement;
    }


    public void Deflect(Vector2 newDirection)
    {
        if(stats.isDamageBuffActive == true)
        {
            SetDamage(stats.damageBuff);
        }

        _direction = newDirection.normalized;
        gameObject.layer = LayerMask.NameToLayer("Deflect");
    }

    public int GetDamage()
    {
        return bulletDamage;
    }

    public int SetDamage(int dmg)
    {
        bulletDamage = dmg;
        return bulletDamage;
    }

    public float GetProjectileSpeed()
    {
        return stats.speed;
    }

    public float SetProjectileSpeed(float spd)
    {
        stats.speed = spd;
        return stats.speed;
    }

    public void ApplyMod(Operations e, float ModValue)
    {
        throw new System.NotImplementedException();
    }
}