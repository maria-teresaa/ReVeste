using UnityEngine;

public class VestirPeca : MonoBehaviour
{
    public GameObject pecaDeRoupa;
    public void AlterarRoupa()
    {
        if (pecaDeRoupa !=null)
        {
            pecaDeRoupa.SetActive(!pecaDeRoupa.activeSelf);
        }
    }
}
