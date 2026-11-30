using UnityEngine;
using UnityEngine.UI;

public class trocarcategoriaUI : MonoBehaviour
{
    public GameObject[] gruposDeRoupas; // Grupo_Tops, Grupo_Casacos, Grupo_Calcas
    public Image[] botoesCategorias;    // As imagens dos botões Tab_Tops, Tab_Casacos, Tab_Calcas

    public Color corSelecionada = new Color(0.85f, 0.78f, 0.98f); // Lilás claro (podes mudar no Inspector)
    public Color corNormal = Color.white;

    void Start()
    {
        AbrirCategoria(0); // Começa logo na primeira categoria (Tops)
    }

    public void AbrirCategoria(int indice)
    {
        for (int i = 0; i < gruposDeRoupas.Length; i++)
        {
            if (gruposDeRoupas[i] != null)
            {
                gruposDeRoupas[i].SetActive(i == indice);
            }

            if (botoesCategorias != null && i < botoesCategorias.Length && botoesCategorias[i] != null)
            {
                botoesCategorias[i].color = (i == indice) ? corSelecionada : corNormal;
            }
        }
    }
}
