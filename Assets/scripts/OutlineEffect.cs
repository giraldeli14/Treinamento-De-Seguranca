using UnityEngine;

/// <summary>
/// Coloca esse script em cada objeto EPI junto com o EPISelector.
/// Ele cria um outline (borda colorida) ao redor do objeto quando
/// o jogador mira nele, sem precisar trocar o material original.
/// 
/// COMO FUNCIONA:
/// Cria uma cópia do mesh ligeiramente maior, com material próprio,
/// visível só por fora — técnica clássica de outline no Built-in RP.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class OutlineEffect : MonoBehaviour
{
    [Header("Cores")]
    public Color corHover     = new Color(1f, 0.85f, 0f, 1f);   // amarelo ao mirar
    public Color corSelecionado = new Color(0.2f, 1f, 0.2f, 1f); // verde ao selecionar

    [Header("Tamanho da borda")]
    [Range(0.01f, 0.1f)]
    public float espessura = 0.03f;

    // ── internos ────────────────────────────────────────────────────
    private GameObject outlineObj;
    private Renderer outlineRenderer;
    private Material outlineMat;

    void Start()
    {
        CriarOutline();
        SetAtivo(false);
    }

    void CriarOutline()
    {
        // Pega o mesh do objeto original
        MeshFilter mf = GetComponentInChildren<MeshFilter>();
        if (mf == null)
        {
            Debug.LogWarning($"[Outline] {gameObject.name} não tem MeshFilter!");
            return;
        }

        // Cria objeto filho só para o outline
        outlineObj = new GameObject("_Outline");
        outlineObj.transform.SetParent(transform, false);
        outlineObj.transform.localPosition = Vector3.zero;
        outlineObj.transform.localRotation = Quaternion.identity;
        outlineObj.transform.localScale    = Vector3.one * (1f + espessura);

        // Copia o mesh
        MeshFilter novoMF = outlineObj.AddComponent<MeshFilter>();
        novoMF.mesh = mf.sharedMesh;

        // Cria o material de outline
        outlineMat = new Material(Shader.Find("Standard"));
        outlineMat.color = corHover;

        // Faz renderizar só o lado de fora (inverte culling)
        outlineMat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Front);
        outlineMat.SetFloat("_Mode", 0); // Opaque
        outlineMat.renderQueue = 1999;   // Renderiza antes dos objetos normais

        outlineRenderer = outlineObj.AddComponent<MeshRenderer>();
        outlineRenderer.material = outlineMat;
        outlineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        outlineRenderer.receiveShadows = false;
    }

    // ── API pública chamada pelo EPISelector ─────────────────────────

    public void MostrarHover()
    {
        if (outlineMat == null) return;
        outlineMat.color = corHover;
        SetAtivo(true);
    }

    public void MostrarSelecionado()
    {
        if (outlineMat == null) return;
        outlineMat.color = corSelecionado;
        outlineObj.transform.localScale = Vector3.one * (1f + espessura * 1.5f);
        SetAtivo(true);
    }

    public void Esconder()
    {
        SetAtivo(false);
    }

    void SetAtivo(bool ativo)
    {
        if (outlineObj != null)
            outlineObj.SetActive(ativo);
    }

    void OnDestroy()
    {
        if (outlineObj != null) Destroy(outlineObj);
        if (outlineMat  != null) Destroy(outlineMat);
    }
}