using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    public int health = 3;
    public bool isDead = false;

    private NavMeshAgent agent;
    private bool justHit = false; // prevents double damage

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || justHit) return;

        justHit = true;

        health -= damage;
        Debug.Log("Enemy Hit! Remaining Health: " + health);

        Invoke(nameof(ResetHit), 0.05f);

        if (health <= 0)
        {
            Die();
        }
    }

    void ResetHit()
    {
        justHit = false;
    }

    void Die()
    {
        isDead = true;

        Debug.Log("Enemy Killed!");

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        Destroy(gameObject, 0.1f);
    }
}