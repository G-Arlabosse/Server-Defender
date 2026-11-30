using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyVisualManager : MonoBehaviour
{
    /// <summary>
    /// Color when the enemy is full life.
    /// </summary>
    [SerializeField] UnityEngine.Color baseColor = UnityEngine.Color.darkGreen;
    /// <summary>
    /// Color when the enemy Die.
    /// </summary>
    [SerializeField] UnityEngine.Color deathColor = UnityEngine.Color.darkRed;

    private MaterialPropertyBlock block;

    [SerializeField] MeshRenderer meshRenderer;
    private static readonly int ColorId = Shader.PropertyToID("_BaseColor");

    private void Start()
    {
        block = new MaterialPropertyBlock();

        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

    }

    /// <summary>
    /// Change the color proportionally to the hp
    /// </summary>
    /// <param name="hp"></param>
    /// <param name="hpMax"></param>
    public void UpdateColor(float hp, float hpMax)
    {
        if (meshRenderer == null) return;

        UnityEngine.Color materialColor = UnityEngine.Color.Lerp(deathColor, baseColor, hp/hpMax);
        meshRenderer.GetPropertyBlock(block);
        block.SetColor(ColorId, materialColor);
        meshRenderer.SetPropertyBlock(block);
    }
}
