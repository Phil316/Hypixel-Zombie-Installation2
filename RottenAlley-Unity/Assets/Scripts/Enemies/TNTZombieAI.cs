using UnityEngine;

public class TNTZombieAI : ZombieAI
{
    public GameObject tntMesh;
    public float runSpeedMultiplier = 1.8f;
    public float explosionRadius = 4f;
    public float explosionDamage = 80f;
    public float fuseTimer = 4f;
    public ParticleSystem explosionVFX;
    public AudioClip explosionSound;

    private float timer;
    private Material tntMat;
    private bool exploded;

    protected override void Start()
    {
        base.Start();
        timer = fuseTimer;
        if (tntMesh != null)
        {
            tntMat = tntMesh.GetComponent<Renderer>().material;
            tntMat.EnableKeyword("_EMISSION");
        }
    }

    protected override void Update()
    {
        base.Update();

        if (state == State.Chase)
            agent.speed = chaseSpeed * runSpeedMultiplier;

        if (state != State.Idle && state != State.Dead)
        {
            timer -= Time.deltaTime;

            if (timer <= 1.5f && tntMat != null)
            {
                float pulse = Mathf.Sin(Time.time * 15f) * 0.5f + 0.5f;
                tntMat.SetColor("_EmissionColor", Color.red * pulse * 3f);
            }

            if (timer <= 0f) Explode();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Barricade"))
            Explode();
    }

    private void Explode()
    {
        if (exploded) return;
        exploded = true;

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IDamageable>(out var dmg))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                float falloff = 1f - Mathf.Clamp01(dist / explosionRadius);
                dmg.TakeDamage(explosionDamage * falloff);
            }
        }

        if (explosionVFX != null) Instantiate(explosionVFX, transform.position, Quaternion.identity);
        if (explosionSound != null) AudioSource.PlayClipAtPoint(explosionSound, transform.position);

        state = State.Dead;
        if (agent != null) agent.enabled = false;
        RaiseZombieDied();
        Destroy(gameObject);
    }
}
