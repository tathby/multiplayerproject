using UnityEngine;
using UnityEngine.AI;

public class PlatformRider : MonoBehaviour
{
    private Transform currentPlatform;
    private Vector3 lastPlatformPos;
    private NavMeshAgent agent;
    private bool ridingPlatform = false;

    // Flag indicating platform is within baked NavMesh
    private bool platformInNavMesh = true;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MovingPlatform"))
        {
            currentPlatform = other.transform.parent;
            lastPlatformPos = currentPlatform.position;
            ridingPlatform = true;

            UpdateAgentPositionFlag();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MovingPlatform"))
        {
            currentPlatform = null;
            ridingPlatform = false;

            agent.updatePosition = true; // return control to NavMesh
        }
    }

    void Update()
    {
        if (ridingPlatform && currentPlatform != null)
        {
            // Move AI manually with platform
            Vector3 delta = currentPlatform.position - lastPlatformPos;
            transform.position += delta;
            lastPlatformPos = currentPlatform.position;

            // Check if platform is within baked NavMesh area
            platformInNavMesh = IsPlatformInNavMesh(currentPlatform);

            UpdateAgentPositionFlag();
        }
    }

    private void UpdateAgentPositionFlag()
    {
        if (ridingPlatform && currentPlatform != null)
        {
            // Only allow NavMeshAgent to update position if the platform is inside the baked NavMesh
            agent.updatePosition = platformInNavMesh;
        }
    }

    // Example check for whether the platform is in baked NavMesh
    private bool IsPlatformInNavMesh(Transform platform)
    {
        NavMeshHit hit;
        // Check a small offset above the platform
        return NavMesh.SamplePosition(platform.position + Vector3.up * 0.5f, out hit, 1f, NavMesh.AllAreas);
    }
}
