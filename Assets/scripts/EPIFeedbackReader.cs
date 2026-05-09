///EPIFeedbackReader.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;  // Se usar TextMeshPro — troque por Text se usar UI clássica

/// <summary>
/// Coloca esse script na sua cena de Feedback.
/// Ele lê o resultado salvo pelo EPIManager e exibe na tela.
/// 
/// SETUP NA CENA DE FEEDBACK:
///  - Crie um Text (ou TMP_Text) para mensagem principal  → txtResultado
///  - Crie um Text (ou TMP_Text) para detalhe dos erros   → txtDetalhe
///  - (opcional) Objetos de celebração/erro para ativar   → objSucesso / objFalha
///  - Crie um botão "Continuar" que chama ProximaCena()
/// </summary>
public class EPIFeedbackReader : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text txtResultado;   // ou Text se não usar TMP
    public TMP_Text txtDetalhe;
    public TMP_Text txtCena;

    [Header("Objetos de Feedback Visual (opcional)")]
    public GameObject objSucesso;   // Ative um efeito de confete, ícone ✔ etc.
    public GameObject objFalha;     // Ative um efeito de erro, ícone ✘ etc.

    [Header("Navegação")]
    public string cenaProxima = "ProximaFase";
    public string cenaRefazer  = "";   // Se quiser permitir refazer, coloque o nome da cena

    void Start()
    {
        LerResultado();
    }

    void LerResultado()
    {
        int cena        = PlayerPrefs.GetInt("epi_cena_origem", 0);
        int acertouTudo = PlayerPrefs.GetInt("epi_acertou_tudo", 0);
        string corretos = PlayerPrefs.GetString("epi_corretos", "");
        string errados  = PlayerPrefs.GetString("epi_errados",  "");
        string faltando = PlayerPrefs.GetString("epi_faltando", "");

        // Cabeçalho da cena
        if (txtCena != null)
            txtCena.text = $"Situação {cena}";

        if (acertouTudo == 1)
        {
            // ── Acerto total ──────────────────────────────────────
            if (txtResultado != null)
                txtResultado.text = "✔ Parabéns! Você escolheu os EPIs corretos!";

            if (txtDetalhe != null)
                txtDetalhe.text = $"EPIs selecionados: {FormatarLista(corretos)}";

            objSucesso?.SetActive(true);
            objFalha?.SetActive(false);
        }
        else
        {
            // ── Erros ─────────────────────────────────────────────
            if (txtResultado != null)
                txtResultado.text = "✘ Atenção! Sua seleção de EPIs estava incorreta.";

            string detalhe = "";
            if (!string.IsNullOrEmpty(corretos) && corretos != "")
                detalhe += $"✔ Corretos: {FormatarLista(corretos)}\n";
            if (!string.IsNullOrEmpty(errados) && errados != "")
                detalhe += $"✘ Não necessários: {FormatarLista(errados)}\n";
            if (!string.IsNullOrEmpty(faltando) && faltando != "")
                detalhe += $"⚠ Faltando: {FormatarLista(faltando)}";

            if (txtDetalhe != null)
                txtDetalhe.text = detalhe.Trim();

            objSucesso?.SetActive(false);
            objFalha?.SetActive(true);
        }
    }

    // Formata "botas,luvas,oculos" → "Botas, Luvas, Óculos"
    string FormatarLista(string csv)
    {
        if (string.IsNullOrEmpty(csv)) return "-";
        var itens = csv.Split(',');
        var formatados = new List<string>();
        foreach (var item in itens)
            formatados.Add(TraducaoEPI(item.Trim()));
        return string.Join(", ", formatados);
    }

    // Traduz os IDs para nomes amigáveis em português
    string TraducaoEPI(string id) => id switch
    {
        "botas"    => "Botas de Segurança",
        "luvas"    => "Luvas",
        "oculos"   => "Óculos de Proteção",
        "capacete" => "Capacete",
        _          => id
    };

    // ── Botões ─────────────────────────────────────────────────────
    public void ProximaCena()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(cenaProxima);
    }

    public void RefazerCena()
    {
        if (!string.IsNullOrEmpty(cenaRefazer))
            UnityEngine.SceneManagement.SceneManager.LoadScene(cenaRefazer);
    }
}