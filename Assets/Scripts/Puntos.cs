using TMPro;
using UnityEngine;

public class Puntos : MonoBehaviour
{
    public static Puntos instancia;
    private int puntos = 0;
    public TMP_Text textoPuntosValor;

    
    void Start()
    {
        puntos = 0;
        textoPuntosValor.text = puntos.ToString();
    }

    
    void Update()
    {

    }
    void Awake()
    {
       
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject); 

        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        if (textoPuntosValor != null)
            textoPuntosValor.text = puntos.ToString();
    }
    public void SumaPuntos()
    {
        puntos++;
        ActualizarTexto(); ;
    }
    public int GetPuntos()
    {
        return puntos;
    }
}
