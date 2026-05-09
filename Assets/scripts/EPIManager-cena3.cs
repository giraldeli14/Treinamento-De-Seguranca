using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// CENA 3 de Escolha de EPI
/// EPIs obrigatórios: capacete, oculos, luvas, botas
/// </summary>
public class EPIManager_Cena3 : MonoBehaviour, IEPIManager
{
    [Header("Configuração da Cena")]
    public string cenaFeedback = "FeedbackCena3";
    public float tempoParaAvancar = 1.5f;

    private readonly HashSet<string> episObrigatorios = new HashSet<string>
    {
        "capacete", "oculos", "luvas", "botas"
    };

    private HashSet<string> episSelecionados = new HashSet<string>();
    private bool validacaoConcluida = false;

    public void RegistrarEscolha(string epiID)
    {
        if (validacaoConcluida) return;

        episSelecionados.Add(epiID);
        Debug.Log($"[Cena3] EPI registrado: {epiID} | Total: {episSelecionados.Count}/{episObrigatorios.Count}");

        if (episSelecionados.IsSupersetOf(episObrigatorios))
        {
            validacaoConcluida = true;
            Debug.Log("[Cena3] Todos os EPIs selecionados! Avançando...");
            Invoke(nameof(IrParaFeedback), tempoParaAvancar);
        }
    }

    void IrParaFeedback()
    {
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
        PlayerPrefs.SetInt("epi_cena_origem", 3);
        PlayerPrefs.Save();

        Debug.Log($"[Cena3] Corretos: {string.Join(", ", corretos)}");
        Debug.Log($"[Cena3] Errados:  {string.Join(", ", errados)}");
        Debug.Log($"[Cena3] Faltando: {string.Join(", ", faltando)}");
    }
}