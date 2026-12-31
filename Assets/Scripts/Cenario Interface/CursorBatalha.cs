using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CursorBatalha : MonoBehaviour
{
    [Header("Cursor")]

    public RectTransform Cursor;
    public Image cursorImage;
    public Button[] botoes;
    public GameObject BotoesDesl;
    public RectTransform posicaoContinuar;

    [Header("Configs")]
    public int QuantidadeOpcoes = 4;
    private int OpcaoAtual = 0;
    public float distanciaEntreOpcoes = 100f;
    public float velocidadePisca = 5f;
    private Vector2 posicaoInicial;
    private Coroutine PiscaPisca;
    public SistemaBatalha sistemaBatalha;


    void Start()
    {
        posicaoInicial = Cursor.anchoredPosition;
        AtualizarCursor();

    }

    void OnEnable()
    {
        PiscaPisca = StartCoroutine(PiscarCursor());
        BotoesDesl.SetActive(true);
    }

    void OnDisable()
    {
        BotoesDesl.SetActive(false);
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
    
    


    // Update is called once per frame
    void Update()
    {
        if (sistemaBatalha.estadoAtual == EstadoBatalha.Vitoria)
        {
            if (Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.E))
            {
                sistemaBatalha.Continuar();
            }

            AtualizarCursor();
            return;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) ||
           Input.GetKeyDown(KeyCode.D))
       
        {
            if (OpcaoAtual < 2)
                OpcaoAtual += 2;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) ||
            Input.GetKeyDown(KeyCode.A))
        {
            if (OpcaoAtual >= 2)
                OpcaoAtual -= 2;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) ||
            Input.GetKeyDown(KeyCode.S))
        {
            if (OpcaoAtual % 2 == 0)
                OpcaoAtual++;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.W))
     
        {
            if (OpcaoAtual % 2 == 1)
                OpcaoAtual--;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            botoes[OpcaoAtual].onClick.Invoke();
        }
        AtualizarCursor();


    }



    public void SelecionarOpcao(int indice)
    {
        if (indice < 0 || indice >= 4)
        {
            return;
        }
        OpcaoAtual = indice;
        AtualizarCursor();
    }
    void AtualizarCursor()
    {
        if (sistemaBatalha.estadoAtual == EstadoBatalha.Vitoria)
        {
            Cursor.position = new Vector2(
                posicaoContinuar.position.x - 175,
                posicaoContinuar.position.y
            );

            return;
        }

        if (botoes == null || botoes.Length < 4)
        {
            return;
        }

        Cursor.position = new Vector2(botoes[OpcaoAtual].transform.position.x - 98, botoes[OpcaoAtual].transform.position.y);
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
