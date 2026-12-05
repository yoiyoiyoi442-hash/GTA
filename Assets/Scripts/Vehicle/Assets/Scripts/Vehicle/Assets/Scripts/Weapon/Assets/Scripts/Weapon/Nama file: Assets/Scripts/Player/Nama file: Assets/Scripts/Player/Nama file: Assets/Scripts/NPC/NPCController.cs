// Unity 2022+, C#, NPC AI — jalan random + panik
// Attach ke NPC GameObject dengan NavMeshAgent

using UnityEngine;
using UnityEngine.AI;

public class NPCController : MonoBehaviour
{
    public enum NPCState { Wander, Panic, Dead }

    [Header("Settings")]
    public float wanderRadius = 15f;
    public float wanderInterval = 4f;
    public float panicSpeed = 6f;
    public float normalSpeed = 2f;

    private NavMeshAgent agent;
    private Animator anim;
    private NPCState state = NPCState.Wander;
    private float wanderTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        agent.speed = normalSpeed;
        SetNewWanderTarget();
    }

    void Update()
    {
        switch (state)
        {
            case NPCState.Wander:
                wanderTimer += Time.deltaTime;
                if (wanderTimer >= wanderInterval)
                {
                    wanderTimer = 0f;
                    SetNewWanderTarget();
                }
                break;

            case NPCState.Panic:
                agent.speed = panicSpeed;
                if (anim != null)
                    anim.SetBool("IsPanicking", true);
                break;
        }

        if (anim != null)
            anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    void SetNewWanderTarget()
    {
        Vector3 randomDir = Random.insideUnitSphere * wanderRadius;
        randomDir += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDir, out hit, wanderRadius, 1))
            agent.SetDestination(hit.position);
    }

    public void Panic()
    {
        state = NPCState.Panic;
        Vector3 fleeDir = transform.position - 
            GameObject.FindGameObjectWithTag("Player").transform.position;
        agent.SetDestination(transform.position + fleeDir * 10f);
    }

    public void Die()
    {
        state = NPCState.Dead;
        agent.enabled = false;
        if (anim != null) anim.SetTrigger("Die");
        Destroy(gameObject, 3f);
    }
}
