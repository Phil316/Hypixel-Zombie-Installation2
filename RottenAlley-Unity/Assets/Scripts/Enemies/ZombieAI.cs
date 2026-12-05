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
                if (dist <= attackRange) state = State.Attack;
                else if (dist > detectRange) state = State.Idle;
                break;

            case State.Attack:
                agent.ResetPath();
                transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
                if (Time.time - lastAttackTime >= attackCooldown)
                {
                    lastAttackTime = Time.time;
                    anim.SetTrigger("Attack");
                }
                if (dist > attackRange) state = State.Chase;
                break;
        }

        anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    // Von einem Animation Event am Angriffs-Treffer-Frame aufrufen
    public void DealDamage()
    {
        if (state != State.Attack) return;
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
