using UnityEngine;

public class KillBoxMonoBehaviorScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered killbox");
        if (other.CompareTag("Player"))
        {
            Debug.Log("Found Player");
            PlayerManager.BroadcastFellOffMap();
        }
        else
        {
            Destroy(other.gameObject);
        }
    }
}