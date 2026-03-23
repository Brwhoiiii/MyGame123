using UnityEngine;
using System.Collections;

public class HitFlash : MonoBehaviour
{
    private Renderer[] renderers;
    private MaterialPropertyBlock propBlock;
    public Color flashColor = Color.white;
    public float flashDuration = 0.1f;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        propBlock = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SetFlash(1f);
        yield return new WaitForSeconds(flashDuration);
        SetFlash(0f);
    }

    private void SetFlash(float amount)
    {
        foreach (var r in renderers)
        {
            r.GetPropertyBlock(propBlock);
            r.material.color = amount > 0 ? flashColor : Color.white;
            r.SetPropertyBlock(propBlock);
        }
    }
}