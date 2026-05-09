using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// CENA 1 de Escolha de EPI
/// EPIs obrigatórios: botas, luvas, oculos, capacete
/// 
/// SETUP:
///  - Crie um GameObject vazio na cena chamado "EPIManager"
///  - Coloque ESSE script nele
///  - Os EPIs da cena devem ter o script EPISelector com os epiIDs:
///      "botas"    → sh_catWorkBoot / sh_catWorkBoot (1)
///      "luvas"    → Mechanical_Gloves / Mechanical_Gloves (1)
///      "oculos"   → g4 (óculos de segurança)
///      "capacete" → Helmet / Helmet (1) / etc.
/// </summary>
public class EPIManager_Cena1 : MonoBehaviour, IEPIManager
{
    [Header("Configuração da Cena")]
    [Tooltip("Nome da próxima cena (tela de feedback)")]
    public string cenaFeedback = "FeedbackCena1";

    [Tooltip("Tempo de espera antes de ir para o feedback (segundos)")]
    public float tempoParaAvancar = 1.5f;

    // EPIs que o jogador DEVE selecionar nessa cena
    private readonly HashSet<string> episObrigatorios = new HashSet<string>
    {
        "botas", "luvas", "oculos", "capacete"
    };

    // EPIs que o jogador realmente selecionou
    private HashSet<string> episSelecionados = new HashSet<string>();

    // Para não chamar várias vezes
    private bool validacaoConcluida = false;

    // ── Chamado pelo EPISelector quando um EPI é olhado por 2s ──────
    public void RegistrarEscolha(string epiID)
    {
        if (validacaoConcluida) return;

        episSelecionados.Add(epiID);
        Debug.Log($"[Cena1] EPI registrado: {epiID} | Total: {episSelecionados.Count}/{episObrigatorios.Count}");

        // Verifica se o jogador já selecionou TODOS os obrigatórios
        if (episSelecionados.IsSupersetOf(episObrigatorios))
        {
            validacaoConcluida = true;
            Debug.Log("[Cena1] Todos os EPIs selecionados! Avançando...");
            Invoke(nameof(IrParaFeedback), tempoParaAvancar);
        }
    }

    void IrParaFeedback()
    {
        // Salva o resultado para a cena de feedback ler
        SalvarResultado();
        SceneManager.LoadScene(cenaFeedback);
    }

    public void ForcrarFeedback(string cenaFeedback)
    {
        if (validacaoConcluida) return;
        validacaoConcluida = true;
        SalvarResultado();
        UnityEngine.SceneManagement.SceneManager.LoadScene(cenaFeedback);
    }

    void SalvarResultado()
    {
        // Descobre quais estão corretos, errados e faltando
        var corretos = new HashSet<string>(episSelecionados);
        corretos.IntersectWith(episObrigatorios);

        var errados = new HashSet<string>(episSelecionados);
        errados.ExceptWith(episObrigatorios);

        var faltando = new HashSet<string>(episObrigatorios);
        faltando.ExceptWith(episSelecionados);

        PlayerPrefs.SetString("epi_corretos", string.Join(",", corretos));
        PlayerPrefs.SetString("epi_errados", string.Join(",", errados));
        PlayerPrefs.SetString("epi_faltando", string.Join(",", faltando));
        PlayerPrefs.SetInt("epi_acertou_tudo", faltando.Count == 0 && errados.Count == 0 ? 1 : 0);
        PlayerPrefs.SetInt("epi_cena_origem", 1);
        PlayerPrefs.Save();

        Debug.Log($"[Cena1] Corretos: {string.Join(", ", corretos)}");
        Debug.Log($"[Cena1] Errados:  {string.Join(", ", errados)}");
        Debug.Log($"[Cena1] Faltando: {string.Join(", ", faltando)}");
    }
}