using TMPro;
using UnityEngine;

public class TimerEnemigos : MonoBehaviour
{
    float timerEnemigo = 0;
    public TMP_Text textoTimerValor;
    
    void Start()
    {
        timerEnemigo = 0;
    }

    
    void Update()
    {
        timerEnemigo += Time.deltaTime;
        textoTimerValor.text = timerEnemigo.ToString("f1");
    }
    public float getTimerEnemigos()
    {
        return timerEnemigo;
    }

    public void ReiniciarTimer()
    {
        timerEnemigo = 0;
    }
}
