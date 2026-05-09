///EPIFeedbackManager.cs

using UnityEngine;
using TMPro;

/// <summary>
/// Coloca esse script num GameObject vazio na cena de feedback.
/// Ele lê o resultado salvo pelo EPIManager e atualiza os textos 3D.
///
/// SETUP:
///  1. Crie um GameObject vazio chamado "FeedbackManager"
///  2. Coloque esse script nele
///  3. Crie um objeto TextMeshPro 3D para o feedback  → arrasta em "textoFeedback"
///  4. Crie um objeto TextMeshPro 3D para os riscos   → arrasta em "textoRiscos"
/// </summary>
public class EPIFeedbackManager : MonoBehaviour
{
    [Header("Objetos de Texto 3D da Cena")]
    [Tooltip("TextMeshPro 3D que mostra o resultado dinâmico (acerto/erro/faltando)")]
    public TMP_Text textoFeedback;

    [Tooltip("TextMeshPro 3D que mostra os riscos (fixo por cena)")]
    public TMP_Text textoRiscos;

    // ── Textos de risco fixos por cena ──────────────────────────────
    private readonly string[] textosRisco = new string[]
    {
        "", // índice 0 — não usado

        // Cena 1
        " Riscos:\n" +
        "  • Enroscamento de roupas e cabelos\n" +
        "  • Esmagamento de mãos\n" +
        "  • Queda de objetos\n" +
        "  • Projeção de peças metálicas\n" +
        "  • Esmagamento de membros\n" +
        "  • Tropeço e queda\n\n" +
        " EPIs obrigatórios:\n" +
        "Capacete, óculos, luvas e botas",

        // Cena 2
        " Riscos:\n" +
        "  • Cortes pela lâmina de corte\n" +
        "  • Enroscamento no rolo de filme\n" +
        "  • Esmagamento de dedos nos roletes\n\n" +
        " EPIs obrigatórios:\n" +
        "Óculos, luvas e botas",

        // Cena 3
        " Riscos:\n" +
        "  • Queda de altura\n" +
        "  • Tombamento do equipamento\n" +
        "  • Atropelamento de pedestres\n" +
        "  • Queda de objetos sobre terceiros\n\n" +
        " EPIs obrigatórios:\n" +
        "Capacete, óculos, luvas e botas",
    };

    void Start()
    {
        int cena        = PlayerPrefs.GetInt   ("epi_cena_origem",  0);
        int acertouTudo = PlayerPrefs.GetInt   ("epi_acertou_tudo", 0);
        string faltando = PlayerPrefs.GetString("epi_faltando",    "");
        string errados  = PlayerPrefs.GetString("epi_errados",     "");
        string corretos = PlayerPrefs.GetString("epi_corretos",    "");

        AtualizarFeedback(acertouTudo, corretos, faltando, errados);
        AtualizarRiscos(cena);
    }

    // ── Feedback dinâmico ───────────────────────────────────────────
    void AtualizarFeedback(int acertouTudo, string corretos, string faltando, string errados)
    {
        if (textoFeedback == null) return;

        string texto = "";

        if (acertouTudo == 1)
        {
            texto  = " Parabéns!\n";
            texto += "Você selecionou todos os\n";
            texto += "EPIs corretamente!\n\n";
            texto += "✔ Selecionados:\n";
            texto += FormatarLista(corretos);
        }
        else
        {
            texto  = " Atenção!\n";
            texto += "Sua seleção de EPIs\nestava incorreta.\n";

            if (!string.IsNullOrEmpty(corretos) && corretos != "")
            {
                texto += " Corretos:\n";
                texto += FormatarLista(corretos) + "\n";
            }

            if (!string.IsNullOrEmpty(faltando) && faltando != "")
            {
                texto += " Faltando:\n";
                texto += FormatarLista(faltando) + "\n";
            }

            if (!string.IsNullOrEmpty(errados) && errados != "")
            {
                texto += " Desnecessários:\n";
                texto += FormatarLista(errados);
            }
        }

        textoFeedback.text = texto.Trim();
    }

    // ── Riscos fixos por cena ───────────────────────────────────────
    void AtualizarRiscos(int cena)
    {
        if (textoRiscos == null) return;

        if (cena >= 1 && cena <= 3)
            textoRiscos.text = textosRisco[cena];
        else
            textoRiscos.text = "Informações não disponíveis.";
    }

    // ── Formata "botas,luvas" → "  • Botas\n  • Luvas" ─────────────
    string FormatarLista(string csv)
    {
        if (string.IsNullOrEmpty(csv)) return "";
        string resultado = "";
        foreach (var item in csv.Split(','))
        {
            string id = item.Trim();
            if (!string.IsNullOrEmpty(id))
                resultado += $"  • {Traduzir(id)}\n";
        }
        return resultado;
    }

    string Traduzir(string id) => id switch
    {
        "botas"    => "Botas de Segurança",
        "luvas"    => "Luvas de Proteção",
        "oculos"   => "Óculos de Proteção",
        "capacete" => "Capacete",
        _          => id
    };
}