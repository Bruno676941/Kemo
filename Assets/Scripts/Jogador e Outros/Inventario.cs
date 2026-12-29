using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Inventario : MonoBehaviour
{
    [Header("Itens")]   
        public int Chaves;
        public int Pocoes;
        public int Moedas;
        public int ItemAtual;
    [Header("Referências")]
    public TMP_Text TextoMoedas;
    public TMP_Text TextoChaves;
    public TMP_Text TextoPocoes;
    public TMP_Text TextoVida;
    public GameObject PainelInventario;
    public GameObject GerenciadorJogo;
    public SistemaBatalha sistemaBatalha;
    public TMP_Text VidaContador;

    private Movimento movimentoJogador;
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TextoMoedas =
            GameObject.Find("TextoMoedas")
            .GetComponent<TMP_Text>();

        TextoChaves =
            GameObject.Find("TextoChaves")
            .GetComponent<TMP_Text>();

        TextoPocoes =
            GameObject.Find("TextoPocoes")
            .GetComponent<TMP_Text>();

        TextoVida =
            GameObject.Find("TextoVida")
            .GetComponent<TMP_Text>();

        PainelInventario =
            GameObject.Find("PainelInventario");

        AtualizarInventario();
    }
    public void AtualizarInventario()
    {
        TextoMoedas.text = "" + Moedas;
        TextoChaves.text = "" + Chaves;
        TextoPocoes.text = "" + Pocoes;
        TextoVida.text = "" + sistemaBatalha.PlayerHP;
    }

    void Start()
    {
        AtualizarInventario();
        

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            PainelInventario.SetActive(!PainelInventario.activeSelf);

            if (movimentoJogador != null)
            {
                movimentoJogador.enabled = !PainelInventario.activeSelf;
            }
        }
    }
    void OnEnable()
    {
        movimentoJogador = FindAnyObjectByType<Movimento>();
            
        ItemAtual = 0;

        if (sistemaBatalha == null)
        {
            return;
        }

        if (VidaContador == null)
        {
            return;
        }

        VidaContador.text = sistemaBatalha.PlayerHP.ToString();
    }
    void OnDisable()
    {
        if (movimentoJogador != null)
        {
            movimentoJogador.enabled = true;
        }
    }
}
