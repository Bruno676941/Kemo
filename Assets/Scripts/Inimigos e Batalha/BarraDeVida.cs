using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ColorUtility = UnityEngine.ColorUtility;
public class BarraDeVida : MonoBehaviour
{
    [Header("Configurações da Barra de Vida Jogador")]
    public Image BarraJogador;
    public TMP_Text TextoVidaJogador;


    [Header("Referências")]
    [SerializeField] private SistemaBatalha jogadorHP;


    [Header("VidaJogador")]
    
      private int VidaAtual;
      private int VidaMaxima;

    void Start()
    {
        if (jogadorHP == null)
        {
            return;
        }
        AtualizarVida();

    }
    void AtualizarVida()
    {
        Debug.Log("Oi" + jogadorHP.PlayerHP);
        VidaMaxima = Mathf.Max(1, jogadorHP.PlayerHPMax);
        VidaAtual = Mathf.Clamp(jogadorHP.PlayerHP, 0, VidaMaxima);
        float porcentagemVida = (float)VidaAtual / VidaMaxima;
        BarraJogador.fillAmount = porcentagemVida;
        TextoVidaJogador.text = VidaAtual + " / " + VidaMaxima;

        if (porcentagemVida >= 0.5f)
        {
            ColorUtility.TryParseHtmlString("#a2e892", out Color cor);
            BarraJogador.color = cor;
        }
        else if (porcentagemVida >= 0.2f)
        {
            ColorUtility.TryParseHtmlString("#f2c750", out Color cor);
            BarraJogador.color = cor;
        }
        else
        {
            ColorUtility.TryParseHtmlString("#e84a5f", out Color cor);
            BarraJogador.color = cor;
        }
    }
    void Update()
    {
        if (jogadorHP == null)
        {
            return;
        }
        Debug.Log("HP lido pela barra: " + jogadorHP.PlayerHP);
        Debug.Log("HP máximo lido pela barra: " + jogadorHP.PlayerHPMax);
        AtualizarVida();
        

    }
}
