using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NavLinkJump : MonoBehaviour
{
    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (agent.isOnOffMeshLink)
        {
            StartCoroutine(JumpAcross(agent.currentOffMeshLinkData));
        }
    }

    IEnumerator JumpAcross(OffMeshLinkData data)
    {
        agent.isStopped = true;

        Vector3 start = agent.transform.position;
        Vector3 end = data.endPos;
        float duration = 0.4f;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float height = 2f * (1 - (t - 0.5f) * (t - 0.5f) * 4f); // parabolic arc

            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += height;

            agent.transform.position = pos;
            yield return null;
        }

        agent.CompleteOffMeshLink();
        agent.isStopped = false;
    }
}
