using UnityEngine;

public class NetworkAnimationBroadcaster : StateMachineBehaviour
{
    // Called when the animator enters the state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerManager.BroadcastAnimation(stateInfo.shortNameHash);
    }
}