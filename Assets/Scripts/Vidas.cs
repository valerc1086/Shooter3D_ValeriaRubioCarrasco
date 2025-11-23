using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Vidas : MonoBehaviour
{
    public GameObject puntoInicial;
    private int vidas = 2;
    public TMP_Text textoVidaValor;
    public CharacterController jugador;
    public TimerEnemigos timerEnemigos;
    public Transform[] enemigos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Jugador").GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void irGameOver()
    {
        if (vidas <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void QuitaVida()
    {
        vidas--;
        textoVidaValor.text = vidas.ToString();
        jugador.enabled = false;
        jugador.transform.position = puntoInicial.transform.position;
        jugador.enabled = true;

        DestruirTodosLosEnemigos();
        timerEnemigos.ReiniciarTimer();

        irGameOver();

    }

    void DestruirTodosLosEnemigos()
    {
        GameObject parentEnemigos = GameObject.Find("ParentEnemigos");
        if (enemigos != null)
        {
            foreach (Transform enemigo in parentEnemigos.transform)
            {
                Destroy(enemigo.gameObject);
            }
        }
    }

    public void SumaVida()
    {
        if(vidas < 2) {
            vidas++;
        }
        
    }
}
