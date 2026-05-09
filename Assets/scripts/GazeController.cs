using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GazeController : MonoBehaviour
{
    public float gazeDistance = 10f;
    public LayerMask epiLayer;

    private EPISelector epiAtual = null;
    private GazeButton botaoAtual = null;
    private GazeButtonUI botaoUIAtual = null;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        // Tenta UI (Canvas World Space)
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = new Vector2(Screen.width / 2, Screen.height / 2);
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        if (results.Count > 0)
        {
            GazeButtonUI novoBotaoUI = results[0].gameObject.GetComponentInParent<GazeButtonUI>();
            if (novoBotaoUI != null)
            {
                if (novoBotaoUI != botaoUIAtual)
                {
                    SairDoAtual();
                    botaoUIAtual = novoBotaoUI;
                    botaoUIAtual.OnGazeEnter();
                }
                return;
            }
        }

        // Tenta objetos 3D
        if (Physics.Raycast(ray, out RaycastHit hit, gazeDistance, epiLayer))
        {
            EPISelector novoEPI = hit.collider.GetComponentInParent<EPISelector>();
            if (novoEPI != null)
            {
                if (novoEPI != epiAtual)
                {
                    SairDoAtual();
                    epiAtual = novoEPI;
                    epiAtual.OnGazeEnter();
                }
                return;
            }

            // ← GetComponent direto E GetComponentInParent
            GazeButton novoBotao = hit.collider.GetComponent<GazeButton>()
                                ?? hit.collider.GetComponentInParent<GazeButton>();
            if (novoBotao != null)
            {
                if (novoBotao != botaoAtual)
                {
                    SairDoAtual();
                    botaoAtual = novoBotao;
                    botaoAtual.OnGazeEnter();
                }
                return;
            }
        }

        SairDoAtual();
    }

    void SairDoAtual()
    {
        epiAtual?.OnGazeExit();
        epiAtual = null;
        botaoUIAtual?.OnGazeExit();
        botaoUIAtual = null;
        botaoAtual?.OnGazeExit();  // ← linha que faltava
        botaoAtual = null;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, transform.forward * gazeDistance);
    }
}