using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CursorInventario : MonoBehaviour
{
    [Header("Cursor")]

    public RectTransform CursorInv;
    public Image cursorImage;
    public RawImage[] opcoes;

    [Header("Configs")]
    public int QuantidadeOpcoes = 3;
    public int OpcaoAtual = 0;
    public float distanciaEntreOpcoes = 50f;
    public float velocidadePisca = 5f;
    private Vector2 posicaoInicial;
    private Coroutine PiscaPisca;


    void Start()
    {
        posicaoInicial = CursorInv.anchoredPosition;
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
        if (opcoes.Length == 0)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || (Input.GetKeyDown(KeyCode.D)))
        {
            OpcaoAtual = Mathf.Min(OpcaoAtual + 1, QuantidadeOpcoes - 1);
       
            AtualizarCursor();
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) || (Input.GetKeyDown(KeyCode.A)))
        {
            OpcaoAtual = Mathf.Max(OpcaoAtual - 1, 0);
 
            AtualizarCursor();
        }
        if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            opcoes[OpcaoAtual].GetComponent<Button>().onClick.Invoke();
        }


    }

    public void SelecionarOpcao(int indice)
    {
        if (indice < 0 || indice >= opcoes.Length)
        {
            return;
        }
        OpcaoAtual = indice;
        AtualizarCursor();
    }
    void AtualizarCursor()
    {
        CursorInv.anchoredPosition = posicaoInicial + Vector2.right * (OpcaoAtual * distanciaEntreOpcoes);
    }
    IEnumerator PiscarCursor()
    {
        while (true)
        {
            Color cor = cursorImage.color;

            cor.a = 1f;
            cursorImage.color = cor;

            yield return new WaitForSecondsRealtime(0.8f);

            cor.a = 0f;
            cursorImage.color = cor;

            yield return new WaitForSecondsRealtime(0.8f);
        }
    }
}
