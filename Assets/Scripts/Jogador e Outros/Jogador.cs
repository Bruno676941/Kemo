using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Movimento : MonoBehaviour
{
    private CharacterController controller;

    [Header("Referências")]
    public Transform Player;
    public Transform CameraTransform;
    public bool pausado = false;
    public GameObject PainelPause;
    public GameObject PainelOpcoes;

    [Header("Movimento")]
    public float VelocidadeMovimento = 5f;
    public float VelocidadeCorrida = 8f;
    public float suavidadeRotacao = 5f;

    [Header("Pulo")]
    public float ForcaPulo = 7f;
    public float Gravidade = -9.81f;
   

    private float VelocidadeY;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }
    void Awake()
    {
        Debug.Log("MOVIMENTO FOI INICIADO!");
        Debug.Log("Componente habilitado: " + enabled);
        Debug.Log("Objeto ativo: " + gameObject.activeInHierarchy);
        Time.timeScale = 1f;
        pausado = false;
    }

    void Update()
    {
     

        float movimentoHorizontal = Input.GetAxis("Horizontal");
        float movimentoVertical = Input.GetAxis("Vertical");

        float velocidadeAtual = Input.GetKey(KeyCode.LeftShift)
            ? VelocidadeCorrida
            : VelocidadeMovimento;

        Vector3 frenteCamera = CameraTransform.forward;
        Vector3 direitaCamera = CameraTransform.right;

        frenteCamera.y = 0;
        direitaCamera.y = 0;

        frenteCamera.Normalize();
        direitaCamera.Normalize();

        Vector3 direcao =
            frenteCamera * movimentoVertical +
            direitaCamera * movimentoHorizontal;

        if (controller.isGrounded)
        {
            VelocidadeY = -2f;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                VelocidadeY = ForcaPulo;
            }
        }

        VelocidadeY += Gravidade * Time.deltaTime;

        Vector3 movimento =
            direcao.normalized * velocidadeAtual;

        movimento.y = VelocidadeY;

        controller.Move(movimento * Time.deltaTime);

        if (direcao.magnitude > 0.1f)
        {
            Quaternion rotacaoDesejada =
                Quaternion.LookRotation(direcao);

            Player.rotation = Quaternion.Slerp(
                Player.rotation,
                rotacaoDesejada,
                suavidadeRotacao * Time.deltaTime
            );
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausado)
            {
                Continuar();
            }
            else
            {
                Pausar();
            }
        }
    }
    public void Pausar()
    {
        Time.timeScale = 0f;
        pausado = true;
        PainelPause.SetActive(true);
    }
    public void Continuar()
    {
        Time.timeScale = 1f;
        pausado = false;
        PainelPause.SetActive(false);
    }
    public void Sair()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
    public void Opções()
    {
        PainelPause.SetActive(false);
        PainelOpcoes.SetActive(true);
    }
    public void Voltar()
    {
        PainelOpcoes.SetActive(false);
        PainelPause.SetActive(true);

    }
}