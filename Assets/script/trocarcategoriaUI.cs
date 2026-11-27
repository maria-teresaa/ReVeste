using UnityEngine;

public class trocarcategoriaUI : MonoBehaviour
{
    public GameObject[] paineisCategorias;

    public void AbrirCategoria(int indicePainel)
    {
        for (int i = 0; i < paineisCategorias.Length; i++)
        {
            if (paineisCategorias[i] != null)
            {
                paineisCategorias[i].SetActive(i == indicePainel);
            }
        }
    }
}
