using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Loja : MonoBehaviour
{
    public GameObject PainelLoja;
    public GameObject Cursor;

    private bool jogadorNaLoja;


    public Inventario inventario;
    private Movimento movimentojogador;
    public TMP_Text TextoItemPocao;
    public TMP_Text TextoItemChave;
    public TMP_Text seudinheiro;

    private CursorLoja cursorLoja;

    private void Start()
    {
        AtualizarLoja();
        
        cursorLoja = Cursor.GetComponent<CursorLoja>();
        cursorLoja.OpcaoAtual = 0;
        seudinheiro.text = " " + inventario.Moedas;
        TextoItemPocao.text =
       " > Poção de vida \n\n > Cura 10 de HP \n\n > Custa 10 moedas"; 

        TextoItemChave.text = " > Chave simples \n\n > Abre portas trancadas \n\n > Custa 5 moedas";
    }
    void AtualizarLoja()
    {
        seudinheiro.text = " " + inventario.Moedas;
    }

    public void Comprar()
    {
 
        if (cursorLoja.OpcaoAtual == 0)
        {
            if (inventario.Moedas >= 10)
            {
                inventario.Moedas -= 10;
                inventario.Pocoes += 1;
                inventario.AtualizarInventario();
                AtualizarLoja();
            }
            else
            {
                Debug.Log("Moedas insuficientes para comprar Poção de Vida.");
                return;
            }

        }
        else if (cursorLoja.OpcaoAtual == 1)
        {
            if (inventario.Moedas >= 5)
            {
                inventario.Moedas -= 5;
                inventario.Chaves += 1;
                inventario.AtualizarInventario();
                AtualizarLoja();
            }
            else
            {
                Debug.Log("Moedas insuficientes para comprar Chave.");
                return;
            }
        }
    }
    public void Sair()
    {
        PainelLoja.SetActive(false);
        movimentojogador.enabled = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Entrou na loja");
            jogadorNaLoja = true;
            movimentojogador = other.GetComponent<Movimento>();

            if (movimentojogador == null)
                movimentojogador = other.GetComponentInParent<Movimento>();
            movimentojogador.enabled = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorNaLoja = false;
            PainelLoja.SetActive(false);
            movimentojogador.enabled = true;
        }
    }

    private void Update()
    {
        if (jogadorNaLoja && Input.GetKeyDown(KeyCode.E))
        {
            PainelLoja.SetActive(true);
            AtualizarLoja();
        }
        if (cursorLoja.OpcaoAtual == 0)
        {
            TextoItemChave.gameObject.SetActive(false);
            TextoItemPocao.gameObject.SetActive(true);
        }
        else if (cursorLoja.OpcaoAtual == 1)
        {
            TextoItemPocao.gameObject.SetActive(false);
            TextoItemChave.gameObject.SetActive(true);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) || (Input.GetKeyDown(KeyCode.S)))
        {
            cursorLoja.OpcaoAtual = Mathf.Min(cursorLoja.OpcaoAtual + 1, cursorLoja.QuantidadeOpcoes - 1);
        }
        if (Input.GetKeyDown(KeyCode.UpArrow) || (Input.GetKeyDown(KeyCode.W)))
        {
            cursorLoja.OpcaoAtual = Mathf.Max(cursorLoja.OpcaoAtual - 1, 0);
        }
    }

}
