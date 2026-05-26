using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class ZombieAI : MonoBehaviour
{
    public Transform player;

    private NavMeshAgent agent;
    private EnemyHealth health;
    private PlayerHealth playerHealth;

    public float updateDelay = 0.3f;
    public float chaseDistance = 30f;
    public float attackDistance = 2f; // ~1 meter
    public int damage = 1;

    public float attackCooldown = 1f; // time between hits
    private float lastAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();

        StartCoroutine(UpdatePath());
    }

    IEnumerator UpdatePath()
    {
        while (true)
        {
            if (health != null && health.isDead)
                yield break;

            if (agent == null || !agent.isOnNavMesh || !agent.enabled)
                yield break;

            if (player != null)
            {
                float distance = Vector3.Distance(transform.position, player.position);

                // ATTACK if close enough
                if (distance <= attackDistance)
                {
                    agent.isStopped = true;

                    if (Time.time > lastAttackTime)
                    {
                        lastAttackTime = Time.time;

                        if (playerHealth != null)
                        {
                            playerHealth.TakeDamage(damage);
                        }
                    }
                }
                else if (distance < chaseDistance)
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.position);
                }
                else
                {
                    agent.ResetPath();
                }
            }

            yield return new WaitForSeconds(updateDelay);
        }
    }
}