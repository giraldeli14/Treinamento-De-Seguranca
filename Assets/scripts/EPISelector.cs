using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Versão atualizada do EPISelector.
/// - Usa OutlineEffect para o brilho (não precisa configurar materiais)
/// - Compatível com câmera única central
/// - Timer de 2s com barra de progresso opcional
/// </summary>
public class EPISelector : MonoBehaviour
{
    [Header("Identificação")]
    [Tooltip("ID único do EPI: 'capacete', 'luvas', 'botas' ou 'oculos'")]
    public string epiID;

    [Header("Tempo de seleção")]
    public float gazeTime = 2f;

    [Header("Barra de progresso (opcional)")]
    [Tooltip("Image do tipo Filled no Canvas. Deixe vazio se não quiser.")]
    public Image progressBar;

    // ── internos ────────────────────────────────────────────────────
    private float gazeTimer   = 0f;
    private bool  estaOlhando = false;
    private bool  selecionado = false;
    private IEPIManager manager;
    private OutlineEffect outline;

    void Start()
    {
        outline = GetComponent<OutlineEffect>();

        foreach (var mb in FindObjectsOfType<MonoBehaviour>())
        {
            if (mb is IEPIManager m) { manager = m; break; }
        }

        if (progressBar != null) progressBar.fillAmount = 0f;
    }

    public void OnGazeEnter()
    {
        if (selecionado) return;
        estaOlhando = true;
        outline?.MostrarHover();
    }

    public void OnGazeExit()
    {
        estaOlhando = false;
        gazeTimer   = 0f;
        if (progressBar != null) progressBar.fillAmount = 0f;
        if (!selecionado) outline?.Esconder();
    }

    void Update()
    {
        if (!estaOlhando || selecionado) return;

        gazeTimer += Time.deltaTime;

        if (progressBar != null)
            progressBar.fillAmount = gazeTimer / gazeTime;

        if (gazeTimer >= gazeTime)
            Selecionar();
    }

    void Selecionar()
    {
        selecionado = true;
        estaOlhando = false;
        gazeTimer   = 0f;

        if (progressBar != null) progressBar.fillAmount = 0f;

        outline?.MostrarSelecionado();
        manager?.RegistrarEscolha(epiID);

        Debug.Log($"[EPI] ✔ Selecionado: {epiID}");
    }

    public bool EstaSelecionado() => selecionado;
}