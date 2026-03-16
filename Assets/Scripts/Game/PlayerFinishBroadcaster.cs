using UnityEngine;

public class PlayerFinishBroadcaster : MonoBehaviour
{
    bool HasCrossed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (HasCrossed) return;
        if (other.gameObject.tag != "Finish") return;

        PlayerManager.BroadcastFinishLineCrossed();
        GameManager.instance.RemovePlayer();

        HasCrossed = true;

        if (GameManager.instance.IsGameOver())
        {
            PlayerManager.BroadcastGameover();
        }
    }
}
