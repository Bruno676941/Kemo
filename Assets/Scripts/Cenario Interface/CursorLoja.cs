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
    private Coroutine PiscaPisca;

    void Start()
    {
        posicaoInicial = CursorLoj.anchoredPosition;
        AtualizarCursor();
    }

    void OnEnable()
    {
        PiscaPisca = StartCoroutine(PiscarCursor());
    }
    void OnDisable()
    {
        if (PiscaPisca != null)
        {
            StopCoroutine(PiscaPisca);
            PiscaPisca = null;
        }
        if (CursorI != null)
        {
            Color cor = CursorI.color;
            cor.a = 1f;
            CursorI.color = cor;
        }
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

            yield return new WaitForSecondsRealtime(0.5f);

            cor.a = 0f;
            CursorI.color = cor;

            yield return new WaitForSecondsRealtime(0.5f);
        }
    }
    void Update()
    {
        if (cursorImagens.Length == 0)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) || (Input.GetKeyDown(KeyCode.S)))
        {
            OpcaoAtual = Mathf.Min(OpcaoAtual + 1, QuantidadeOpcoes - 1);

            AtualizarCursor();
        }
        if (Input.GetKeyDown(KeyCode.UpArrow) || (Input.GetKeyDown(KeyCode.W)))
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
