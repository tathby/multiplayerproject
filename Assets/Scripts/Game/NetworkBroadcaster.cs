using UnityEngine;

public class NetworkBroadcaster : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        PlayerManager.BroadcastPositionUpdate(transform);
    }
}
