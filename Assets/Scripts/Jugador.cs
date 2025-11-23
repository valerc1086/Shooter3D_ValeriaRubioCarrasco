using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador : MonoBehaviour
{
    [Header("Movimiento")]
    private Vector2 inputMovimiento;
    public CharacterController characterController;
    public float velocidad = 5f;
    private Vector3 movimientoActual;
    private float sensibilidadRaton = 0.5f;


    [Header("vista")]
    private Vector2 inputVista;
    public Camera camera;
    private float rangoVisionArribaAbajo = 50f;
    private float rotacionVertical;


    [Header("Disparo")]

    public Transform puntoDisparo;
    public GameObject bala;
    public float fuerzaDisparo = 1500f;
    public float tasaDisparo = 0.5f;
    private float tiempoEntreDisparos = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        GestionaMovimiento();
        GestionaRotacion();
    }

    private void OnMove(InputValue inputValue)
    {
        inputMovimiento = inputValue.Get<Vector2>();
    }

    private void OnLook(InputValue inputValue)
    {
        inputVista = inputValue.Get<Vector2>();
    }

    private void OnAttack(InputValue inputValue)
    {       //Time.time --> el tiempo al principio del frame en el que estamos
        if (Time.time > tiempoEntreDisparos)
        {
            GameObject nuevaBala;
            nuevaBala = Instantiate(bala, puntoDisparo.position, puntoDisparo.rotation);

            //giramos la bala porque sino aparece en vertical
            nuevaBala.transform.Rotate(90, 0, 0);
            nuevaBala.GetComponent<Rigidbody>().AddForce(puntoDisparo.forward * fuerzaDisparo);

            //actualizamos el tiempo de disparo
            tiempoEntreDisparos = Time.time + tasaDisparo;

            //si la bala no toca con nada, que se destruya
            Destroy(nuevaBala, 2);

        }
    }
    private void GestionaMovimiento()
    {
        Vector3 direccionMundo = CalculaDireccionMundo();
        movimientoActual.x = direccionMundo.x;
        movimientoActual.z = direccionMundo.z;


        characterController.Move(movimientoActual * velocidad * Time.deltaTime);
    }

    private void GestionaRotacion()
    {
        float rotacionRatonX = inputVista.x * sensibilidadRaton;
        float rotacionRatonY = inputVista.y * sensibilidadRaton;

        AplicaRotacionHorizontal(rotacionRatonX);
        AplicaRotacionVertical(rotacionRatonY);


    }

    private void AplicaRotacionHorizontal(float rotacionRatonX)
    {
        transform.Rotate(0, rotacionRatonX, 0);
    }

    private void AplicaRotacionVertical(float rotacionRatonY)
    {
        rotacionVertical = Mathf.Clamp(rotacionVertical - rotacionRatonY, -rangoVisionArribaAbajo, rangoVisionArribaAbajo);
        camera.transform.localRotation = Quaternion.Euler(rotacionVertical, 0, 0);
    }

    private Vector3 CalculaDireccionMundo()
    {
        Vector3 inputDireccion = new Vector3(inputMovimiento.x, 0, inputMovimiento.y);
        Vector3 direccionMundo = transform.TransformDirection(inputDireccion);

        return direccionMundo.normalized;
    }

   
}

