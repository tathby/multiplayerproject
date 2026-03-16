using UnityEngine;
using UnityEngine.EventSystems;

public class JumpButton: MonoBehaviour, IPointerDownHandler
{
    [Header("Reference to your player movement script")]
    public PlayerController player;

    public void OnPointerDown(PointerEventData eventData)
    {
        FireJump();
    }

    private void FireJump()
    {
        player.Jump();   // <-- call your jump function here
    }
}
