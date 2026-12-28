using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject Opcoes;
    public GameObject menu;

    void Start()
    {
        Opcoes.SetActive(false);
        menu.SetActive(true);
    }

    public void Jogar()
    {
        Debug.Log("Iniciando o jogo...");
        SceneManager.LoadScene("Fase1");
    }

    public void MostrarOpcoes()
    {
        Opcoes.SetActive(true);
        menu.SetActive(false);
    }
    public void Voltar()
    {
        Opcoes.SetActive(false);
        menu.SetActive(true);
    }
}
