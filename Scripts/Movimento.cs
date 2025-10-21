using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movimento : MonoBehaviour
{

   // private Vector2 InputDeMovimento;

    //private Vector2 Direcao;

    //private Rigidbody2D oRigidbody;

    [SerializeField]public float velocidadeDoObj;
    public bool raquete1;
    public bool raquete2;

    public float yminimo;
    public float ymaximo;
    public float xmaximo;
    public float xminimo;
    void Start()
    {
        //oRigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (raquete1 == true)
        {
            MovimentacaoRaquete1();

        }
        else
        {
            MovimentacaoRaquete2();
        }
    }

    private void MovimentacaoRaquete1()
    {
        transform.position = new Vector2(Mathf.Clamp(transform.position.x, xminimo, xmaximo), Mathf.Clamp(transform.position.y, yminimo, ymaximo));

        if (Input.GetKey(KeyCode.W))
        {
            //acessar e transformar a variavel                  \/ para a raquete manter a msm velocidade em computadores lentos e rapidos
            transform.Translate(Vector2.up * velocidadeDoObj * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector2.down * velocidadeDoObj * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector2.right * velocidadeDoObj * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector2.left * velocidadeDoObj * Time.deltaTime);
        }
        //InputDeMovimento = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    private void MovimentacaoRaquete2()
    {
        transform.position = new Vector2(Mathf.Clamp(transform.position.x, xminimo, xmaximo), Mathf.Clamp(transform.position.y, yminimo, ymaximo));

        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(Vector2.up * velocidadeDoObj * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(Vector2.down * velocidadeDoObj * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector2.left * velocidadeDoObj * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector2.right * velocidadeDoObj * Time.deltaTime);
        }
    }

    private void MovimentarObj()
    {
        //Direcao = InputDeMovimento.normalized;
        //oRigidbody.velocity = Direcao * velocidadeDoObj;
    }

}
