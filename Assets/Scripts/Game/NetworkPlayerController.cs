using TMPro;
using UnityEngine;

public class NetworkPlayerController : MonoBehaviour
{
    [SerializeField] Animator m_Animator;
    [SerializeField] Canvas m_Canvas;
    [SerializeField] TextMeshProUGUI m_PlayerName;
    [SerializeField] SkinnedMeshRenderer m_MeshRenderer;
    public void Init(string playerName,string colorHex)
    {
        m_Canvas.worldCamera = Camera.main;
        m_PlayerName.text = playerName;

        Material dynamicMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        if (ColorUtility.TryParseHtmlString(colorHex, out Color color))
        {
            dynamicMat.color = color; // Set the color
        }
        else
        {
            Debug.LogWarning("Invalid color hex: " + colorHex);
            dynamicMat.color = Color.red;
        }

        // Assign the material to the SkinnedMeshRenderer
        m_MeshRenderer.material = dynamicMat;
    }

    public void ApplyUpdate(PlayerTransformUpdate update)
    {
        transform.position = update.Position;
        transform.eulerAngles = update.Rotation;
    }

    public void ApplyUpdate(PlayerAnimationUpdate update)
    {
        m_Animator.Play(update.ShortNameHash, 0, 0f);
        m_Animator.Update(0f);
    }
}
