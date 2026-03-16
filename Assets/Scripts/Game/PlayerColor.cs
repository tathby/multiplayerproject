using UnityEngine;

public class PlayerColor : MonoBehaviour
{
    public SkinnedMeshRenderer m_MeshRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Material dynamicMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        dynamicMat.color = UserManager.GetUserColor();
        m_MeshRenderer.material = dynamicMat;
    }
}
