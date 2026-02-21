using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyFollower : MonoBehaviour
{
    public Transform player;
    public GameObject enemyPrefab;

    private NavMeshAgent agent;
    private bool isDead;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        
        
    }

    void Start()
    {

    }

    void Update()
    {
       
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }

        // 🔴 ВАЖНО: перезапуск агента
        agent.isStopped = false;
        agent.ResetPath();

        if (isDead) return;

        if (player != null && agent.isOnNavMesh)
        {
            agent.SetDestination(player.position);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        SpawnClone();
        
        Destroy(gameObject);
        
    }

    void SpawnClone()
    {
        Vector3 spawnPos = transform.position;

        // 🔴 ГАРАНТИРУЕМ NavMesh
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            spawnPos = hit.position;
        }

        GameObject clone = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        // 🔴 ПРИНУДИТЕЛЬНАЯ ИНИЦИАЛИЗАЦИЯ
        NavMeshAgent cloneAgent = clone.GetComponent<NavMeshAgent>();
        if (cloneAgent != null)
        {
            cloneAgent.enabled = false;
            cloneAgent.enabled = true;
        }

        EnemyFollower cloneScript = clone.GetComponent<EnemyFollower>();
        if (cloneScript != null)
        {
            cloneScript.player = player;
            cloneScript.enemyPrefab = enemyPrefab;
        }
    }
}
