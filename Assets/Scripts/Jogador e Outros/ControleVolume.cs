using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ControleVolume : MonoBehaviour
{
    public AudioMixer mixer;
    public TMP_Text ValorVolume;
    public TMP_Text ValorVolume2;
    public TMP_Text Descricao;
    public Slider musicaSlider;
    public Slider SliderSE;

    [SerializeField] public CursorOpcoes opcaoAtual;
    void Start()
    {
        musicaSlider.onValueChanged.AddListener(AlterarMusica);
        AlterarMusica(musicaSlider.value);

        SliderSE.onValueChanged.AddListener(AlterarMusicaSE);
        AlterarMusicaSE(SliderSE.value);
    }
    void Update()
    {
        
        if (opcaoAtual.OpcaoAtual == 0)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow) ||
           Input.GetKeyDown(KeyCode.D))
            {
                musicaSlider.value += 15;
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow) ||
                Input.GetKeyDown(KeyCode.A))
            {
                musicaSlider.value -= 15;
            }

            Descricao.text = "Altera o volume das músicas.";
        }
        else if (opcaoAtual.OpcaoAtual == 1)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow) ||
           Input.GetKeyDown(KeyCode.D))
            {
                SliderSE.value += 15;
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow) ||
                Input.GetKeyDown(KeyCode.A))
            {
                SliderSE.value -= 15;
            }
            Descricao.text = "Altera o volume dos efeitos sonoros.";
        }
        else if (opcaoAtual.OpcaoAtual == 2)
        {
            Descricao.text = "Sai do menu de opções.";
        }
        else
        {
            return;
        }
        
       
    }

    public void AlterarMusica(float volume)
    {
        ValorVolume.text = volume.ToString();
        float db = volume <= 0
                ? -80f
                : Mathf.Log10(volume / 100f) * 20f;

        mixer.SetFloat("MusicVolume", db);

    }
    public void AlterarMusicaSE(float volume)
    {
        ValorVolume2.text = volume.ToString();
        float db = volume <= 0
                ? -80f
                : Mathf.Log10(volume / 100f) * 20f;

        bool resultado = mixer.SetFloat("SEVolume", db);

        Debug.Log("SE Mixer: " + resultado);
    }
}
