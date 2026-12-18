using UnityEngine;

public class VestirPeca : MonoBehaviour
{
    public GameObject[] pecasDaCategoria;
    public nivel_roupeiro gestorNivel;
    public int xpPorTroca = 25;
    private int indiceAtual = -1;

    public void SelecionarPeca(int indice)
    {
        if (pecasDaCategoria == null || indice < 0 || indice >= pecasDaCategoria.Length) return;
        if (pecasDaCategoria[indice] == null) return;

        if (indiceAtual == indice && pecasDaCategoria[indice].activeSelf)
        {
            pecasDaCategoria[indice].SetActive(false);
            indiceAtual = -1;
            return;
        }

        for (int i = 0; i < pecasDaCategoria.Length; i++)
        {
            if (pecasDaCategoria[i] != null)
            {
                pecasDaCategoria[i].SetActive(false);
            }
        }

        pecasDaCategoria[indice].SetActive(true);
        indiceAtual = indice;

        if (gestorNivel != null)
        {
            gestorNivel.GainExperience(xpPorTroca);
        }
    }
}