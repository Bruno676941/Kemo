using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CursorMenu : MonoBehaviour
{
    [Header("Cursor")]

    public RectTransform Cursor;
    public Image cursorImage;
    public Button[] botoes;

    [Header("Configs")]
    public int QuantidadeOpcoes = 3;
    private int OpcaoAtual = 0;
    public float distanciaEntreOpcoes = 50f;
    public float velocidadePisca = 5f;
    private Vector2 posicaoInicial;


    void Start()
    {
        posicaoInicial = Cursor.anchoredPosition;
        AtualizarCursor();
        StartCoroutine(PiscarCursor());
    }

    // Update is called once per frame
    void Update()
    {
        if (botoes.Length == 0)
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
