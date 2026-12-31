using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ColorUtility = UnityEngine.ColorUtility;
public enum EstadoBatalha
{
    TurnoJogador,
    TurnoInimigo,
    Vitoria,
    Derrota
}

public class SistemaBatalha : MonoBehaviour
{
    public EstadoBatalha estadoAtual;
    public int PlayerHP;
    public int PlayerHPMax;
    public bool defendendo = false;
    public bool atacando = false;
    public bool estadoNeutro;
    public int iniciativa;

    [Header("Referências")]
    public Transform Jogador;
    public Vector3 PosicaoAnteriorJogador;
    public Vector3 PosicaoAnteriorInimigo;

    public TMP_Text TextoTurno;

    [Header("Configurações da Barra de Vida Inimigo")]
    public Image BarraInimigo;
    public TMP_Text TextoNomeInimigo;

    [Header("Canvas")]
    public GameObject PainelBatalha;

    public GameObject BotaoContinuar;
    public GameObject PainelKemo;
    public GameObject PainelInimigo;

    public Button BotaoAtaque;
    public Button BotaoDefesa;

    public Button BotaoItem;
    public Button BotaoFugir;

    public TMP_Text TextoResultado;
    public TMP_Text TextoKemo;
    public Inventario inventario;

    [SerializeField] public Movimento movimentoJogador;
    public List<Inimigo> inimigos = new List<Inimigo>();
    private Inimigo inimigoAtual;
    private int InimigoVidaMax;
    private int InimigoVidaAtual;
    private GameObject inimigoObjetoAtual;

    public StatusJogador statusJogador;

    public GameObject PainelItem;
    public GameObject PainelGameOver;
    void Start()
    {
        AtualizarVida();
        statusJogador.InicializarStatus();
        PlayerHP = statusJogador.vida;
        PlayerHPMax = statusJogador.vida;
        PainelGameOver.SetActive(false);
        AtualizarUI();
    }
    void AtualizarVida()
    {
        if (inimigoAtual == null)
            return;

        InimigoVidaMax = Mathf.Max(1, inimigoAtual.HPMax);
        InimigoVidaAtual = Mathf.Clamp(inimigoAtual.HP, 0, InimigoVidaMax);
        float porcentagemVida = (float)InimigoVidaAtual / InimigoVidaMax;
        BarraInimigo.fillAmount = porcentagemVida;

        if (porcentagemVida >= 0.5f)
        {
            ColorUtility.TryParseHtmlString("#a2e892", out Color cor);
            BarraInimigo.color = cor;
        }
        else if (porcentagemVida >= 0.2f)
        {
            ColorUtility.TryParseHtmlString("#f2c750", out Color cor);
            BarraInimigo.color = cor;
        }
        else
        {
            ColorUtility.TryParseHtmlString("#e84a5f", out Color cor);
            BarraInimigo.color = cor;
        }
    }
    private void Update()
    {
        AtualizarVida();
    }
    public void IniciarBatalha()
    {
        Debug.Log("BATALHA INICIADA: " + inimigoAtual.Nome);
        TextoKemo.gameObject.SetActive(true);
        TextoKemo.text = "O que Kemo irá fazer?";
        movimentoJogador.enabled = false;
        PosicaoAnteriorJogador = movimentoJogador.transform.position;
        PosicaoAnteriorInimigo = inimigoObjetoAtual.transform.position;
        Vector3 direcao = (inimigoObjetoAtual.transform.position - Jogador.position).normalized;

        direcao.y = 0;
        Jogador.position -= direcao * 2f;

        inimigoObjetoAtual.transform.position += direcao * 2f;



        inimigoObjetoAtual.GetComponent<InimigoIA>();
        if (inimigoObjetoAtual.GetComponent<InimigoIA>() != null)
        {
            inimigoObjetoAtual.GetComponent<InimigoIA>().enabled = false;
        }

        Jogador.LookAt(inimigoObjetoAtual.transform);

        Vector3 rotacao = Jogador.eulerAngles;
        Jogador.rotation = Quaternion.Euler(0, rotacao.y, 0);
        inimigoObjetoAtual.transform.LookAt(Jogador.transform);
        if (SceneManager.GetActiveScene().name == "Fase2")
        {
            inimigoObjetoAtual.transform.Rotate(0, 90, 0);
        }
        else if (SceneManager.GetActiveScene().name == "Fase4")
        {
            inimigoObjetoAtual.transform.Rotate(0, 90, 20);
        }


        inimigoAtual.HP = inimigoAtual.HPMax;
        atacando = false;
        defendendo = false;
        estadoNeutro = true;
        AtualizarUI();
        PainelBatalha.SetActive(true);
        PainelKemo.SetActive(true);
        PainelInimigo.SetActive(true);
        TextoTurno.gameObject.SetActive(true);
        BotaoAtaque.gameObject.SetActive(true);
        TextoResultado.gameObject.SetActive(false);
        BotaoContinuar.SetActive(false);
        BotaoItem.gameObject.SetActive(true);
        BotaoDefesa.gameObject.SetActive(true);
        BotaoFugir.gameObject.SetActive(true);
        DefinirPrimeiroTurno();



    }
    public void defesa()
    {
        if (estadoAtual != EstadoBatalha.TurnoJogador)
        {
            return;

        }
        defendendo = true;
        estadoNeutro = false;

        AtualizarUI();

        estadoAtual = EstadoBatalha.TurnoInimigo;
        BotaoDefesa.interactable = false;
        BotaoAtaque.interactable = false;
        BotaoItem.interactable = false;
        StartCoroutine(AtaqueInimigo());

    }
    public void Atacar()
    {
        Debug.Log("Clique recebido");
        atacando = true;
        defendendo = false;
        estadoNeutro = false;
        TextoKemo.gameObject.SetActive(true);
        Debug.Log(estadoAtual);
        if (estadoAtual != EstadoBatalha.TurnoJogador)
        {
            return;
        }

        atacando = true;
        defendendo = false;
        estadoNeutro = false;

        TextoKemo.gameObject.SetActive(true);
        AtualizarUI();


        inimigoAtual.HP -= statusJogador.dano;
        if (inimigoAtual.HP <= 0)
        {

            Destroy(inimigoObjetoAtual);
            estadoAtual = EstadoBatalha.Vitoria;

            TextoKemo.text = "Kemo venceu!\nVocê ganha " + inimigoAtual.Recompensa + "  moedas";
            estadoAtual = EstadoBatalha.Vitoria;
            inventario.Moedas += inimigoAtual.Recompensa;
            inventario.AtualizarInventario();
            BotaoContinuar.SetActive(true);
            TextoResultado.gameObject.SetActive(true);
            TextoKemo.gameObject.SetActive(true);
            BotaoContinuar.SetActive(true);
            TextoTurno.gameObject.SetActive(false);
            BotaoAtaque.gameObject.SetActive(false);
            BotaoItem.gameObject.SetActive(false);
            BotaoDefesa.gameObject.SetActive(false);
            BotaoFugir.gameObject.SetActive(false);
            return;
        }

        if (PlayerHP <= 0)
        {
            TextoKemo.text = "Game Over";
            estadoAtual = EstadoBatalha.Derrota;
            TextoTurno.gameObject.SetActive(false);
            BotaoAtaque.gameObject.SetActive(false);
            BotaoItem.gameObject.SetActive(false);
            BotaoDefesa.gameObject.SetActive(false);
            movimentoJogador.enabled = true;
            return;
        }
        AtualizarUI();

        estadoAtual = EstadoBatalha.TurnoInimigo;
        TextoTurno.text = "Turno do Inimigo";
        TextoResultado.gameObject.SetActive(true);
        BotaoAtaque.interactable = false;
        BotaoItem.interactable = false;
        BotaoDefesa.interactable = false;
        StartCoroutine(AtaqueInimigo());

    }
    void DefinirPrimeiroTurno()
    {
        int iniciativaJogador = statusJogador.iniciativa;
        int iniciativaInimigo = inimigoAtual.iniciativa;

        if (iniciativaJogador > iniciativaInimigo)
        {
            estadoAtual = EstadoBatalha.TurnoJogador;
        }
        else if (iniciativaInimigo > iniciativaJogador)
        {
            estadoAtual = EstadoBatalha.TurnoInimigo;
        }
        else
        {
            int resultado = UnityEngine.Random.Range(1, 3);

            if (resultado == 1)
            {
                estadoAtual = EstadoBatalha.TurnoInimigo;
            }
            else
            {
                estadoAtual = EstadoBatalha.TurnoJogador;
            }
        }

        if (estadoAtual == EstadoBatalha.TurnoJogador)
        {
            TextoTurno.text = "Turno do Jogador";
            BotaoAtaque.interactable = true;
            BotaoItem.interactable = true;
            BotaoDefesa.interactable = true;
            AtualizarUI();
        }
        else
        {
            TextoTurno.text = "Turno do Inimigo";

            BotaoAtaque.interactable = false;
            BotaoItem.interactable = false;
            BotaoDefesa.interactable = false;

            StartCoroutine(AtaqueInimigo());
        }
    }
    IEnumerator AtaqueInimigo()
    {
        TextoResultado.gameObject.SetActive(false);

        yield return new WaitForSeconds(1f);

        if (defendendo == true)
        {
            PlayerHP -= Mathf.CeilToInt(inimigoAtual.Dano / 2);
            defendendo = false;
        }

        else
        {
            PlayerHP -= inimigoAtual.Dano;
        }


        if (PlayerHP <= 0)
        {
            estadoAtual = EstadoBatalha.Derrota;

            BotaoContinuar.SetActive(false);

            PainelGameOver.SetActive(true);

            yield break;
        }

        atacando = false;
        defendendo = false;
        estadoNeutro = true;

        TextoResultado.gameObject.SetActive(false);

        estadoAtual = EstadoBatalha.TurnoJogador;
        TextoTurno.text = "Turno do Jogador!";

        AtualizarUI();

        BotaoAtaque.interactable = true;
        BotaoItem.interactable = true;
        BotaoDefesa.interactable = true;
    }

    public void ReiniciarJogo()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
    public void Continuar()
    {
        if (SceneManager.GetActiveScene().name == "Fase1" || SceneManager.GetActiveScene().name == "Fase4")
        {
            Jogador.position =
    PosicaoAnteriorJogador + Vector3.up * 1f;
        }
        else
            Jogador.position = PosicaoAnteriorJogador;

        PainelBatalha.SetActive(false);
        PainelKemo.SetActive(false);
        PainelInimigo.SetActive(false);
        PainelKemo.SetActive(false);
        PainelInimigo.SetActive(false);
        movimentoJogador.enabled = true;
    }
    void AtualizarUI()
    {
        if (atacando)
        {
            TextoKemo.text = "Kemo ataca!";
        }
        else if (defendendo)
        {
            TextoKemo.text = "Kemo defendeu!";
        }
        else if (estadoNeutro)
        {
            TextoKemo.text = "O que Kemo irá fazer?";
        }

    }
    public void definirInimigo(string Nome, GameObject objeto)
    {

        inimigoAtual = inimigos.Find(inimigo => inimigo.Nome == Nome);
        TextoNomeInimigo.text = inimigoAtual.Nome + "!";
        inimigoObjetoAtual = objeto;
    }
    public void AbrirItens()
    {
        PainelItem.SetActive(true);
        BotaoAtaque.gameObject.SetActive(false);
        BotaoItem.gameObject.SetActive(false);
        TextoTurno.gameObject.SetActive(false);
        BotaoDefesa.gameObject.SetActive(false);
        BotaoFugir.gameObject.SetActive(false);
           }
    public void FecharItens()
    {
        PainelItem.SetActive(false);
        PainelBatalha.SetActive(true);
        BotaoAtaque.gameObject.SetActive(true);
        BotaoItem.gameObject.SetActive(true);
        TextoTurno.gameObject.SetActive(true);
        BotaoDefesa.gameObject.SetActive(true);
        BotaoFugir.gameObject.SetActive(true);
    }

    public void Fugir()
    {
        if (statusJogador.iniciativa > inimigoAtual.iniciativa)
        {
            StartCoroutine(EscaparBatalha());
        }
        else if (statusJogador.iniciativa == inimigoAtual.iniciativa)
        {
            int ChanceEscapar = UnityEngine.Random.Range(1, 3);

            if (ChanceEscapar == 1)
            {
               
                PainelBatalha.SetActive(false);
            }
            else
            {
                TextoKemo.text = "Kemo não conseguiu escapar!";
                estadoAtual = EstadoBatalha.TurnoInimigo;
            }
        }
        else if (statusJogador.iniciativa < inimigoAtual.iniciativa)
        {
            TextoKemo.text = "Kemo não conseguiu escapar!";
            estadoAtual = EstadoBatalha.TurnoInimigo;
        }
    }


    public void UsarPocao()
    {
        if (estadoAtual != EstadoBatalha.TurnoJogador)
        {
            return;
        }
        if (inventario.Pocoes > 0)
        {
            PlayerHP += 10;
            inventario.Pocoes -= 1;
            inventario.AtualizarInventario();
            TextoKemo.text = "Kemo se cura!";
            AtualizarUI();
            estadoAtual = EstadoBatalha.TurnoInimigo;
            TextoTurno.text = "Turno do inimigo!";
            BotaoAtaque.interactable = false;
            BotaoItem.interactable = false;
            PainelItem.SetActive(false);
            PainelBatalha.SetActive(true);
            BotaoAtaque.gameObject.SetActive(true);
            BotaoItem.gameObject.SetActive(true);
            BotaoDefesa.gameObject.SetActive(true);
            BotaoFugir.gameObject.SetActive(true);
            TextoTurno.gameObject.SetActive(true);
            StartCoroutine(AtaqueInimigo());
        }
    }
    IEnumerator EscaparBatalha() {

        
        TextoKemo.text = "Kemo escapou!";
        yield return new WaitForSeconds(2f);
        PainelBatalha.SetActive(false);
        movimentoJogador.enabled = true;

    }

}


