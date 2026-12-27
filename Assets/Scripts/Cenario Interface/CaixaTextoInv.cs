using TMPro;
using UnityEngine;

public class CaixaTextoInv : MonoBehaviour
{
    [Header("Caixa")]
    public GameObject CaixaTexto;
    public TMP_Text TextoCaixa;

    [Header("Configs")]
    [SerializeField] private CursorInventario cursorInventario;
    [SerializeField] private Inventario painelAtivo;

    void Start()
    {
        CaixaTexto.SetActive(false);
    }

    void Update()
    {
        if (cursorInventario == null ||
            painelAtivo == null ||
            CaixaTexto == null ||
            TextoCaixa == null)
        {
            return;
        }

        // Verifica se o painel do inventário está ativo.
        bool inventarioAberto = painelAtivo.gameObject.activeInHierarchy;

        CaixaTexto.SetActive(inventarioAberto);

        if (!inventarioAberto)
            return;

        if (cursorInventario.OpcaoAtual == 0)
        {
            TextoCaixa.text = "Moeda";
        }
        else if (cursorInventario.OpcaoAtual == 1)
        {
            TextoCaixa.text = "Chave";
        }
        else if (cursorInventario.OpcaoAtual == 2)
        {
            TextoCaixa.text = "Poção";
        }
    }
}
