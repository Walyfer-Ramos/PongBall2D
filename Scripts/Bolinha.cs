using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bolinha : MonoBehaviour
{


    public float velocidadeDaBolinha;
    public Rigidbody2D oRigidbody2D;

    // Start is called before the first frame update
    void Start()
    {
        oRigidbody2D.velocity = new Vector2(velocidadeDaBolinha, velocidadeDaBolinha) * Time.deltaTime;
    }

    // Update is called once per frame
    void Update()
    {

    }
    

}
