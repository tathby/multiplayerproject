using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [Header("Assign your Player here")]
    public Transform player;

    [Header("Movement Settings")]
    public float updateRate = 0.2f;  // how often to refresh path
    private float nextUpdate;

    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null) return;

        // Update the destination at a fixed rate
        if (Time.time >= nextUpdate)
        {
            nextUpdate = Time.time + updateRate;
            agent.SetDestination(player.position);
        }
    }
}
