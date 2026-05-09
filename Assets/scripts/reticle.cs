using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mira (+) para VR Google Cardboard.
/// 
/// SETUP:
///  1. Crie um Canvas filho do VRCamera
///     - Canvas > Render Mode: World Space
///     - Canvas > posição Z: ~0.5 (ou quanto preferir)
///     - Canvas > Scale: 0.001 (deixa pequeno no mundo 3D)
///  2. Crie um Image dentro do Canvas para o reticle
///     - Coloque esse script no Canvas ou num objeto vazio filho
///     - Arraste o Image para o campo "reticleImage"
///  3. A sprite pode ser um simples "+" ou um círculo — ou use o gerado aqui em código
/// </summary>
public class Reticle : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Image do Canvas que representa a mira")]
    public Image reticleImage;

    [Header("Aparência")]
    public Color corNormal   = new Color(1f, 1f, 1f, 0.85f);
    public Color corHover    = new Color(0.2f, 1f, 0.2f, 1f);   // verde ao mirar EPI
    public float tamanhoNormal = 24f;
    public float tamanhoHover  = 32f;

    [Header("Animação")]
    public float velocidadeTransicao = 8f;

    private float tamanhoAlvo;
    private Color corAlvo;
    private RectTransform rt;

    void Start()
    {
        rt = reticleImage.rectTransform;
        tamanhoAlvo = tamanhoNormal;
        corAlvo = corNormal;

        // Se não tiver sprite atribuída, gera um "+" em código
        if (reticleImage.sprite == null)
            reticleImage.sprite = CriarSpriteCruz();
    }

    void Update()
    {
        // Suaviza tamanho e cor
        float t = Time.deltaTime * velocidadeTransicao;
        rt.sizeDelta = Vector2.Lerp(rt.sizeDelta, Vector2.one * tamanhoAlvo, t);
        reticleImage.color = Color.Lerp(reticleImage.color, corAlvo, t);
    }

    /// <summary>Chame isso quando o olhar acertar um EPI</summary>
    public void SetHover(bool hover)
    {
        tamanhoAlvo = hover ? tamanhoHover : tamanhoNormal;
        corAlvo     = hover ? corHover     : corNormal;
    }

    // ── Gera sprite "+" em runtime ─────────────────────────────────
    Sprite CriarSpriteCruz()
    {
        int size = 64;
        int espessura = 6;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        // Transparente
        Color[] pixels = new Color[size * size];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

        int meio = size / 2;

        // Linha horizontal
        for (int x = 8; x < size - 8; x++)
            for (int dy = -espessura/2; dy <= espessura/2; dy++)
                pixels[(meio + dy) * size + x] = Color.white;

        // Linha vertical
        for (int y = 8; y < size - 8; y++)
            for (int dx = -espessura/2; dx <= espessura/2; dx++)
                pixels[y * size + (meio + dx)] = Color.white;

        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}