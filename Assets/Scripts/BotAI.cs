using UnityEngine;
using UnityEngine.AI;

public class BotAI : MonoBehaviour
{
    public Transform player;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null)
            return;

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(player.position);
        }
    }
}
