using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CursorLoja : MonoBehaviour
{
    [Header("Cursor")]
    public RectTransform CursorLoj;
    public Image CursorI;
    public Image[] cursorImagens;

    [Header("Configs")]

    public int QuantidadeOpcoes = 2;
    public int OpcaoAtual = 0;
    public float distanciaEntreOpcoes = 50f;
    public float velocidadePisca = 5f;
    private Vector2 posicaoInicial;

    void Start()
    {
        posicaoInicial = CursorLoj.anchoredPosition;
        StartCoroutine(PiscarCursor());
        AtualizarCursor();
    }
    public void SelecionarOpcao(int indice)
    {
        if (indice < 0 || indice >= cursorImagens.Length)
        {
            return;
        }
        OpcaoAtual = indice;
        AtualizarCursor();
    }

    void AtualizarCursor()
    {
        CursorLoj.anchoredPosition = posicaoInicial + Vector2.down * (OpcaoAtual * distanciaEntreOpcoes);
    }
    IEnumerator PiscarCursor()
    {
        while (true)
        {
            Color cor = CursorI.color;

            cor.a = 1f;
            CursorI.color = cor;

            yield return new WaitForSecondsRealtime(0.8f);

            cor.a = 0f;
            CursorI.color = cor;

            yield return new WaitForSecondsRealtime(0.8f);
        }
    }
    void Update()
    {
        if (cursorImagens.Length == 0)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            OpcaoAtual = Mathf.Min(OpcaoAtual + 1, QuantidadeOpcoes - 1);

            AtualizarCursor();
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            OpcaoAtual = Mathf.Max(OpcaoAtual - 1, 0);

            AtualizarCursor();
        }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            CursorI.GetComponent<Button>().onClick.Invoke();
        }


    }

}
