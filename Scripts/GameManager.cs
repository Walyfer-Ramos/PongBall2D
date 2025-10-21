using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Net.Http.Headers;
using System;

public class GameManager : MonoBehaviour
{

    public int pontuacaoRaquete1;

    public int pontuacaoRaquete2;

    public Text textoPlacar;

    [SerializeField]private String voltarAoMenu = "TelaDeCadastro";

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(voltarAoMenu);
        }
    }

    public void AumentarPontuacaoRaquete1()
    {
        pontuacaoRaquete1 += 1;
        AtualizarPlacar();
    }

    public void AumentarPontuacaoRaquete2()
    {
        pontuacaoRaquete2 += 1;
        AtualizarPlacar(); 
    }

    public void AtualizarPlacar()
    {
        textoPlacar.text = pontuacaoRaquete1 + " X " + pontuacaoRaquete2;
    }
}
