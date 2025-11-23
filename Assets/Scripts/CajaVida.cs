using UnityEngine;

public class CajaVida : MonoBehaviour
{
    public Transform[] posiciones;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Jugador")){
            FindAnyObjectByType<Vidas>().SumaVida();

            Recolocar();

        }
    }

    void Recolocar()
    {
        int pos = Random.Range(0, posiciones.Length);
        transform.position = posiciones[pos].position;
    }
}
