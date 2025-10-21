using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewBehaviourScript : MonoBehaviour
{

    [SerializeField] private string cena = "Game";

    public void Cena()
    {
        SceneManager.LoadScene(cena);
    }
}
