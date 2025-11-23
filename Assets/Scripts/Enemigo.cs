using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Enemigo : MonoBehaviour
{
    private UnityEngine.AI.NavMeshAgent navMeshAgent;
    private Transform playerTransform;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        playerTransform = FindAnyObjectByType<Jugador>().transform;

    
    }


    void Update()
    {
        if (playerTransform != null && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.destination = playerTransform.position;
        }
    }

   private void OnTriggerEnter(Collider collision)
    {
        
        if (collision.gameObject.CompareTag("Jugador"))
        {
            FindAnyObjectByType<Vidas>().QuitaVida();
        }
    }
}
