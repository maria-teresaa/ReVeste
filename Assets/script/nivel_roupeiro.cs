using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class nivel_roupeiro : MonoBehaviour
{
    public Slider barraXP;
    public TMP_Text textoNivel;

    public int nivel = 1;
    public int xpAtual = 0;
    public int xpPorNivel = 100;

    void Start()
    {
        AtualizarUI();
    }

    public void GanharXP(int quantidade)
    {
        xpAtual += quantidade;

        while (xpAtual >= xpPorNivel)
        {
            xpAtual -= xpPorNivel;
            nivel++;
        }

        AtualizarUI();
    }

    void AtualizarUI()
    {
        if (barraXP != null)
        {
            barraXP.maxValue = xpPorNivel;
            barraXP.value = xpAtual;
        }

        if (textoNivel != null)
        {
            textoNivel.text = "Nível " + nivel;
        }
    }
}
