using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int numPlayersStillRacing;

    private void Awake()
    {
        instance = this;
    }

    public bool IsGameOver()
    {
        Debug.Log(string.Format("numPlayersStillRacing:{0}", numPlayersStillRacing));
        return numPlayersStillRacing <= 0;
    }

    public void AddPlayer()
    {
        numPlayersStillRacing++;
    }

    public void RemovePlayer()
    {
        Debug.Log(string.Format("numPlayersStillRacing:{0}", numPlayersStillRacing));
        numPlayersStillRacing--;
    }
}
