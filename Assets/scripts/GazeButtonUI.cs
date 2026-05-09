using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GazeButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float gazeTime = 2f;
    public string cenaNome;
    public bool sairAplicacao = false;
    public Image progressBar; // opcional

    private float timer = 0f;
    private bool olhando = false;
    private bool ativado = false;

    public void OnPointerEnter(PointerEventData e) { if (!ativado) olhando = true; }
    public void OnPointerExit(PointerEventData e)
    {
        olhando = false;
        timer = 0f;
        if (progressBar != null) progressBar.fillAmount = 0f;
    }

    void Update()
    {
        if (!olhando || ativado) return;
        timer += Time.deltaTime;
        if (progressBar != null) progressBar.fillAmount = timer / gazeTime;
        if (timer >= gazeTime) Ativar();
    }

    void Ativar()
    {
        ativado = true;
        if (progressBar != null) progressBar.fillAmount = 1f;
        Invoke(nameof(Executar), 0.3f);
    }

    void Executar()
    {
        if (sairAplicacao) { Application.Quit(); return; }

        foreach (var mb in FindObjectsOfType<MonoBehaviour>())
        {
            if (mb is IEPIManager manager)
            {
                manager.ForcrarFeedback(cenaNome);
                return;
            }
        }

        if (!string.IsNullOrEmpty(cenaNome))
            UnityEngine.SceneManagement.SceneManager.LoadScene(cenaNome);
    }

    public void OnGazeEnter() { if (!ativado) olhando = true; }
    public void OnGazeExit()
    {
        olhando = false;
        timer = 0f;
        if (progressBar != null) progressBar.fillAmount = 0f;
    }
}