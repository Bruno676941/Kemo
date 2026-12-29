using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public class CursorOpcoes : MonoBehaviour
{
    [Header("Cursor")]

    public RectTransform Cursor;
    public Image cursorImage;
    public Button[] botoes;

    [Header("Configs")]
    public int QuantidadeOpcoes = 3;
    public int OpcaoAtual = 0;
    public float distanciaEntreOpcoes = 50f;
    public float velocidadePisca = 5f;
    private Vector2 posicaoInicial;
    private Coroutine PiscaPisca;


    void Start()
    {
        posicaoInicial = Cursor.anchoredPosition;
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
