using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Botão ativado por gaze (olhar por X segundos).
/// Coloca esse script num objeto 3D (Quad ou Cube achatado) na cena.
/// Ele preenche um arco ao redor enquanto o jogador olha, e dispara a ação.
///
/// SETUP:
///  1. Crie um objeto 3D > Quad na cena (vai ser o botão)
///  2. Coloque esse script nele
///  3. Coloque na Layer "EPI" (o GazeController já detecta essa layer)
///  4. Adicione um TextMeshPro > 3D Text como filho pro texto do botão
///  5. Configure o nome da cena no campo "cenaNome"
/// </summary>
public class GazeButton : MonoBehaviour
{
    [Header("Ação")]
    [Tooltip("Nome exato da cena pra carregar ao clicar")]
    public string cenaNome;
    public bool sairAplicacao = false; // ← adiciona isso

    [Header("Tempo")]
    public float gazeTime = 2f;

    [Header("Aparência")]
    public Color corNormal = new Color(0.15f, 0.15f, 0.15f, 0.9f);
    public Color corHover = new Color(0.0f, 0.5f, 1.0f, 1.0f);
    public Color corCompleto = new Color(0.0f, 0.85f, 0.3f, 1.0f);

    [Header("Referências (opcional)")]
    [Tooltip("Image do tipo Filled pra mostrar progresso. Deixe vazio se não quiser.")]
    public Image progressArc;
    [Tooltip("Renderer do fundo do botão")]
    public Renderer fundoRenderer;

    // ── internos ────────────────────────────────────────────────────
    private float gazeTimer = 0f;
    private bool estaOlhando = false;
    private bool ativado = false;
    private Material mat;

    void Start()
    {
        if (fundoRenderer == null)
            fundoRenderer = GetComponent<Renderer>();

        if (fundoRenderer != null)
        {
            mat = new Material(Shader.Find("Sprites/Default"));

            mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.SetFloat("_Surface", 1); // 1 = Transparent
            mat.SetFloat("_Blend", 0);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            mat.color = corNormal;
            fundoRenderer.material = mat;
        }

        if (progressArc != null) progressArc.fillAmount = 0f;
    }

    // ── chamados pelo GazeController (mesma interface do EPISelector) ──

    public void OnGazeEnter()
    {
        if (ativado) return;
        estaOlhando = true;
        SetCor(corHover);
    }

    public void OnGazeExit()
    {
        estaOlhando = false;
        gazeTimer = 0f;
        if (progressArc != null) progressArc.fillAmount = 0f;
        if (!ativado) SetCor(corNormal);
    }

    void Update()
    {
        if (!estaOlhando || ativado) return;

        gazeTimer += Time.deltaTime;
        if (progressArc != null)
            progressArc.fillAmount = gazeTimer / gazeTime;

        if (gazeTimer >= gazeTime)
            Ativar();
    }

    void Ativar()
    {
        ativado = true;
        SetCor(corCompleto);
        if (progressArc != null) progressArc.fillAmount = 1f;
        Debug.Log($"[GazeButton] Carregando cena: {cenaNome}");
        Invoke(nameof(CarregarCena), 0.3f);
    }

    void CarregarCena()
    {
        if (sairAplicacao)
        {
            Application.Quit();
            return;
        }

        // Tenta encontrar o EPIManager e salvar resultado antes de avançar
        foreach (var mb in FindObjectsOfType<MonoBehaviour>())
        {
            if (mb is IEPIManager manager)
            {
                manager.ForcrarFeedback(cenaNome);
                return;
            }
        }

        // Se não achar EPIManager, vai direto
        if (!string.IsNullOrEmpty(cenaNome))
            UnityEngine.SceneManagement.SceneManager.LoadScene(cenaNome);
    }

    void SetCor(Color c)
    {
        if (mat != null) mat.color = c;
    }
}