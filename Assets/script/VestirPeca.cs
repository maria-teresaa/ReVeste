using UnityEngine;

public class VestirPeca : MonoBehaviour
{
    public GameObject[] pecasDaCategoria;
    public nivel_roupeiro gestorNivel;
    public int xpPorTroca = 25;
    private int indiceAtual = -1;

    public void SelecionarPeca(int indice)
    {
        Debug.Log("Clicou na peça: " + indice);
        if (pecasDaCategoria == null || indice < 0 || indice >= pecasDaCategoria.Length) return;

        if (indiceAtual == indice && pecasDaCategoria[indice].activeSelf)
        {
            pecasDaCategoria[indice].SetActive(false);
            indiceAtual = -1;
            return;
        }

        for (int i = 0; i < pecasDaCategoria.Length; i++)
        {
            pecasDaCategoria[i].SetActive(false);
        }

        pecasDaCategoria[indice].SetActive(true);
        indiceAtual = indice;

        if (gestorNivel != null)
        {
            gestorNivel.GainExperience(xpPorTroca);
        }
    }
}
