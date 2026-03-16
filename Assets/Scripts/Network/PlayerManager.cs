using Photon.Client;
using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour, IOnEventCallback
{
    private static PlayerManager instance;

    public GameObject networkPlayer;

    private Dictionary<string, NetworkPlayerController> networkPlayers = new Dictionary<string, NetworkPlayerController>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        PhotonConnector.GetClient().AddCallbackTarget(this);

        GameManager.instance.AddPlayer();

        SessionUser[] sessionUsers = SessionManager.GetUsers();
        for (int i = 0; i < sessionUsers.Length; i++)
        {
            AddPlayer(sessionUsers[i]);
            GameManager.instance.AddPlayer();
        }
    }

    public static void BroadcastPositionUpdate(Transform t)
    {
        var content = new Dictionary<string, object>
        {
            {"positionX", t.position.x},
            {"positionY", t.position.y},
            {"positionZ", t.position.z},
            {"rotationX", t.eulerAngles.x},
            {"rotationY", t.eulerAngles.y},
            {"rotationZ", t.eulerAngles.z}
        };

        BroadcastMessage(PhotonEventCodes.PlayerTransformUpdate, content, ReceiverGroup.Others, SendOptions.SendReliable);
    }

    public static void BroadcastAnimation(int shortNameHash)
    {
        var content = new Dictionary<string, object>
        {
            {"shortNameHash", shortNameHash}
        };

        BroadcastMessage(PhotonEventCodes.PlayerAnimationUpdate, content, ReceiverGroup.Others, SendOptions.SendUnreliable);
    }

    public static void BroadcastFinishLineCrossed()
    {
        var content = new Dictionary<string, object>
        {
            {"test", "test"}
        };
        BroadcastMessage(PhotonEventCodes.FinishLineReached, content, ReceiverGroup.All, SendOptions.SendReliable);
    }

    public static void BroadcastFellOffMap()
    {
        Debug.Log("Broadcasted Message");
        var content = new Dictionary<string, object>
        {
            {"fall", "test"}
        };
        BroadcastMessage(PhotonEventCodes.FellOffMap, content, ReceiverGroup.All, SendOptions.SendReliable);
    }
    //this is a test comment
    public static void BroadcastGameover()
    {
        if (UserManager.GetUserID() != BCConfig.GetCurrentHostID()) return;

        var content = new Dictionary<string, object>
        {
            {"test", "test"}
        };
        BroadcastMessage(PhotonEventCodes.Gameover, content, ReceiverGroup.All, SendOptions.SendReliable);
    }

    private static void BroadcastMessage(PhotonEventCodes eventCode, Dictionary<string, object> content, ReceiverGroup receiverGroup, SendOptions sendOptions)
    {
        content["playerId"] = UserManager.GetUserID();

        var options = new RaiseEventArgs
        {
            Receivers = ReceiverGroup.Others
        };

        PhotonConnector.GetClient().OpRaiseEvent(
            (byte)eventCode,
            content,
            options,
            sendOptions
        );
    }

    private void AddPlayer(SessionUser user)
    {
        if (networkPlayers.ContainsKey(user.PlayerId)) return;

        GameObject prefab = networkPlayer;

        GameObject player = Instantiate(prefab);
        player.name = $"Player_{user.PlayerId}";

        NetworkPlayerController networkPlayerController = player.GetComponent<NetworkPlayerController>();
        networkPlayerController.Init(user.PlayerName, user.Attributes.colorHex);

        networkPlayers[user.PlayerId] = networkPlayerController;

    }

    public static NetworkPlayerController GetNetworkPlayerByPlayerId(string playerId)
    {
        instance.networkPlayers.TryGetValue(playerId, out NetworkPlayerController player);
        return player;
    }

    public void OnEvent(EventData photonEvent)
    {
        //Debug.Log(photonEvent);
        var data = photonEvent.CustomData as Dictionary<string, object>;
        if (data == null) return;

        string playerId = data["playerId"].ToString();
        if (playerId == UserManager.GetUserID()) return;

        NetworkPlayerController player = GetNetworkPlayerByPlayerId(playerId);
        if (player == null) return;


        switch ((PhotonEventCodes)photonEvent.Code)
        {
            case PhotonEventCodes.PlayerTransformUpdate:
                player.ApplyUpdate(new PlayerTransformUpdate(data));
                break;

            case PhotonEventCodes.PlayerAnimationUpdate:
                player.ApplyUpdate(new PlayerAnimationUpdate(data));
                break;
            case PhotonEventCodes.FellOffMap:
                Debug.Log("Remove Player");
                GameManager.instance.RemovePlayer();
                if (GameManager.instance.IsGameOver())
                {
                    BroadcastGameover();
                }
                break;
            case PhotonEventCodes.FinishLineReached:

                Debug.Log("Remove Player");

                GameManager.instance.RemovePlayer();

                if (GameManager.instance.IsGameOver())
                {
                    BroadcastGameover();
                }

                break;
            case PhotonEventCodes.Gameover:
                SceneManager.LoadScene("NetworkDemo");
                break;
            default:
                Debug.Log("invalid event code");
                break;
        }
    }
}
