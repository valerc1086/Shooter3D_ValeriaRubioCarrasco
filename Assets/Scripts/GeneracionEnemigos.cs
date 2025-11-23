using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GeneracionEnemigos : MonoBehaviour
{
    public Transform parentObjectEnemigos;

    public Transform[] puntosInicio;
    private float tiempoEntreEnemigos = 0;

    public GameObject enemigoA;
    public GameObject enemigoB;

    public TimerEnemigos timerEnemigo;
    public float refrescoEnemigo = 1.0f;
    public float velocidadEnemigo = 3.5f;
    public float dificultadEnemigos = 0;

    void Start()
    {
        timerEnemigo = FindAnyObjectByType<TimerEnemigos>();
        StartCoroutine("DificultadCreacionEnemigos");
    }


    void Update()
    {
        dificultadEnemigos = timerEnemigo.getTimerEnemigos();

        if (dificultadEnemigos > 0 && dificultadEnemigos < 30)
        {
            refrescoEnemigo = 2.0f;
            velocidadEnemigo = 3.5f;
        }
        if (dificultadEnemigos >= 30 && dificultadEnemigos < 60)
        {
            refrescoEnemigo = 1.0f;
            velocidadEnemigo = 4.0f;
        }

        if (dificultadEnemigos >= 60)
        {
            refrescoEnemigo = 0.5f;
            velocidadEnemigo = 4.5f;
        }

    }

    IEnumerator DificultadCreacionEnemigos()
    {
        yield return new WaitForSeconds(refrescoEnemigo);
        CrearEnemigos();
        StartCoroutine("DificultadCreacionEnemigos");

    }
    void CrearEnemigos()
    {
        

        if (Time.time > tiempoEntreEnemigos)
        {
            int punto = Random.Range(0, puntosInicio.Length);

            GameObject prefabElegido = (Random.value < 0.5f) ? enemigoA : enemigoB;
            
            int aleatorioPuntosInicio = Random.Range(0, 3);
            GameObject nuevoEnemigo;
            nuevoEnemigo = Instantiate(prefabElegido, puntosInicio[aleatorioPuntosInicio].position, puntosInicio[aleatorioPuntosInicio].rotation, parentObjectEnemigos);

            NavMeshAgent agent = nuevoEnemigo.GetComponent<NavMeshAgent>();

            agent.speed = velocidadEnemigo;


        }
    }
}
