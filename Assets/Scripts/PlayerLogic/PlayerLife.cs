using UnityEngine;

public class PlayerLife : MonoBehaviour, IDamageable, IModifiable
{
    [SerializeField] private LayerMask projectileMask;
    [SerializeField] private Vector2 hitboxSize = Vector2.one;

    [SerializeField] private PlayerStats stats;

    private int currentHealth;

    void Awake()
    {
        currentHealth = stats.maxHealth;
    }

    private void OnEnable()
    {
        
        EventBus<ProjectilePayload>.Subscribe("OnPlayerHit", OnPlayerHit);

    }

    private void OnDisable()
    {
        
        EventBus<ProjectilePayload>.Unsubscribe("OnPlayerHit", OnPlayerHit);
    }

    private void OnPlayerHit(IEventPayload payload)
    {
        int damage = ((ProjectilePayload)payload).projectileDamage;
        TakeDamage(damage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Vector3 center = transform.position ;
        Gizmos.DrawWireCube(center, hitboxSize);
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("danno al player");

        currentHealth -= damage;


        if (currentHealth < 0)
        {

            // evento Gameover

        }

        EventBus<HeartsPayload>.Raise("OnHeartUpdate", new HeartsPayload { hearts_number = currentHealth });
    }

    public void ApplyMod(Operations op, float ModValue)
    {
        // fai uno switch case con le operazioni e poi inserisci il calcolo
    }
}
