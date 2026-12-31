using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CursorItensBatalha: MonoBehaviour
{
    [Header("Cursor")]

    public RectTransform Cursor;
    public Image cursorImage;
    public TMP_Text QuantidadePocoes;
    public Button[] botoes;

    [Header("Configs")]
    public int QuantidadeOpcoes = 3;
    private int OpcaoAtual = 0;
    public float distanciaEntreOpcoes = 50f;
    public float velocidadePisca = 5f;
    private Vector2 posicaoInicial;
    private Coroutine PiscaPisca;
    [SerializeField] private Inventario pocoesQtd;
    [SerializeField] private CursorBatalha BotoesDesativar;


    void Start()
    {
        posicaoInicial = Cursor.anchoredPosition;
        AtualizarCursor();
    }

    void OnEnable()
    {
        PiscaPisca = StartCoroutine(PiscarCursor());
        QuantidadePocoes.gameObject.SetActive(true);
        QuantidadePocoes.text = "" + pocoesQtd.Pocoes + "x";

        BotoesDesativar.BotoesDesl.SetActive(false);
    }
    void OnDisable()
    {
        QuantidadePocoes.gameObject.SetActive(false);
        BotoesDesativar.BotoesDesl.SetActive(true);
        if (PiscaPisca != null)
        {
            StopCoroutine(PiscaPisca);
            PiscaPisca = null;
        }
        if (cursorImage != null)
        {
            Color cor = cursorImage.color;
            cor.a = 1f;
            cursorImage.color = cor;
        }
    }
    void Update()
    {
        if (botoes.Length == 0)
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
        if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            botoes[OpcaoAtual].onClick.Invoke();
        }


    }

    public void SelecionarOpcao(int indice)
    {
        if (indice < 0 || indice >= botoes.Length)
        {
            return;
        }
        OpcaoAtual = indice;
        AtualizarCursor();
    }
    void AtualizarCursor()
    {
        Cursor.anchoredPosition = posicaoInicial + Vector2.down * (OpcaoAtual * distanciaEntreOpcoes);
    }
    IEnumerator PiscarCursor()
    {
        while (true)
        {
            Color cor = cursorImage.color;

            cor.a = 1f;
            cursorImage.color = cor;

            yield return new WaitForSecondsRealtime(0.4f);

            cor.a = 0f;
            cursorImage.color = cor;

            yield return new WaitForSecondsRealtime(0.4f);
        }
    }
}
