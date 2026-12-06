using UnityEngine;
using UnityEngine.AI;

public interface IDamageable
{
    void TakeDamage(float damage);
}

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieAI : MonoBehaviour, IDamageable
{
    protected enum State { Idle, Chase, Attack, Dead }

    [SerializeField] protected float detectRange = 15f;
    [SerializeField] protected float attackRange = 1.8f;
    [SerializeField] protected float attackCooldown = 1.5f;
    [SerializeField] protected float attackDamage = 20f;
    [SerializeField] protected float chaseSpeed = 3.5f;
    [SerializeField] protected float maxHealth = 100f;

    protected NavMeshAgent agent;
    protected Animator anim;
    protected Transform player;
    protected Transform attackTarget; // Spieler ODER eine Barrikade, je nachdem was im Weg steht
    protected State state;
    protected float health;
    protected float lastAttackTime = -99f;

    public event System.Action OnZombieDied;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        health = maxHealth;
        agent.speed = chaseSpeed;
    }

    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    protected virtual void Update()
    {
        if (state == State.Dead || player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        switch (state)
        {
            case State.Idle:
                if (dist <= detectRange) state = State.Chase;
                break;

            case State.Chase:
                agent.SetDestination(player.position);
                var blockingBarricade = FindBarricadeInRange();
                if (blockingBarricade != null)
                {
                    attackTarget = blockingBarricade;
                    state = State.Attack;
                }
                else if (dist <= attackRange)
                {
                    attackTarget = player;
                    state = State.Attack;
                }
                else if (dist > detectRange) state = State.Idle;
                break;

            case State.Attack:
                agent.ResetPath();
                if (attackTarget != null)
                    transform.LookAt(new Vector3(attackTarget.position.x, transform.position.y, attackTarget.position.z));
                if (Time.time - lastAttackTime >= attackCooldown)
                {
                    lastAttackTime = Time.time;
                    anim.SetTrigger("Attack");
                }

                // Zurück zu Chase, wenn Ziel weg/kaputt ist oder außer Reichweite
                bool barricadeStillBlocking = attackTarget != null && attackTarget.CompareTag("Barricade")
                    && FindBarricadeInRange() == attackTarget;
                bool playerStillInRange = attackTarget == player && dist <= attackRange;
                if (!barricadeStillBlocking && !playerStillInRange) state = State.Chase;
                break;
        }

        anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    // Prüft, ob eine Barrikade in Angriffsreichweite steht (versperrt den Weg zum Spieler)
    protected Transform FindBarricadeInRange()
    {
        var hits = Physics.OverlapSphere(transform.position, attackRange);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Barricade") && hit.TryGetComponent<Barricade>(out var b) && !b.IsFullyOpen)
                return hit.transform;
        }
        return null;
    }

    // Von einem Animation Event am Angriffs-Treffer-Frame aufrufen
    public void DealDamage()
    {
        if (state != State.Attack || attackTarget == null) return;

        if (attackTarget.CompareTag("Barricade"))
        {
            if (attackTarget.TryGetComponent<Barricade>(out var barricade))
                barricade.TakeDamage(attackDamage);
            return;
        }

        var hits = Physics.OverlapSphere(transform.position + transform.forward, attackRange);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player") && hit.TryGetComponent<IDamageable>(out var dmg))
                dmg.TakeDamage(attackDamage);
        }
    }

    public virtual void TakeDamage(float damage)
    {
        if (state == State.Dead) return;
        health -= damage;
        anim.SetTrigger("Hit");
        if (health <= 0f) Die();
    }

    protected virtual void Die()
    {
        state = State.Dead;
        agent.enabled = false;
        anim.SetTrigger("Die");
        RaiseZombieDied();
        OnDeath();
        Destroy(gameObject, 3f);
    }

    // Für Subklassen, die den Tod anders behandeln (z.B. Explosion statt Standard-Die())
    protected void RaiseZombieDied() => OnZombieDied?.Invoke();

    // Hook für Subklassen / Ragdoll / Loot-Drop
    protected virtual void OnDeath() { }
}
