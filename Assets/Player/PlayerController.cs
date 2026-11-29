using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


// Obliga a que el GameObject tenga un Rigidbody2D: si no lo tiene, Unity lo añade solo.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{

    [Header("Movement")]
    // Velocidad de la nave
    [SerializeField] private float speed = 8f;
    // Margen respecto al borde de la pantalla para que la nave no quede cortada.
    [SerializeField] private float screenPadding = 0.5f;

    [Space]
    [Header("Input Actions")]
    // Referencias a las acciones del asset PlayerControls (se asignan en el Inspector).
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference shot;
    [SerializeField] private InputActionReference bomb;

    [Space]
    [Header("Shot")]
    // Prefab del disparo
    [SerializeField] private GameObject shotPrefab;
    // Punto desde el que sale el disparo
    [SerializeField] private Transform shotPosition;
    // Segundos mínimos entre disparo y disparo
    [SerializeField] private float fireRate = 0.2f;


    private Rigidbody2D rb2D;    
    private Camera mainCamera;    
    private Vector2 rawMovement;  // Dirección que marca el jugador
    private bool isShooting;      // ¿Está el jugador manteniendo pulsado el botón de disparo?
    private float nextShotTime;   // Momento a partir del cual puede volver a disparar.


    // Awake: se ejecuta una sola vez al crear el objeto. Aquí obtenemos las referencias.
    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    // OnEnable: se ejecuta cuando el objeto se activa.
    // Activamos las acciones y nos suscribimos (+=) a los eventos de movimiento.
    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        shot.action.started += OnShot;
        shot.action.canceled += OnShot;
    }

    // OnDisable: se ejecuta cuando el objeto se desactiva o se destruye.
    // Todo lo que suscribimos con += lo quitamos con -= para evitar errores.
    private void OnDisable()
    {
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();
        shot.action.started -= OnShot;
        shot.action.canceled -= OnShot;
    }

    private void FixedUpdate()
    {
        // Nueva posición = posición actual + dirección * velocidad * tiempo 
        Vector2 targetPosition = rb2D.position + rawMovement * speed * Time.fixedDeltaTime;

        // Movemos el Rigidbody a esa posición
        rb2D.MovePosition(ClampToScreen(targetPosition));
    }

    // Update: se ejecuta una vez por frame. Aquí gestionamos el disparo
    private void Update()
    {
        // Si mantiene pulsado y ya ha pasado el tiempo de cadencia...
        if (isShooting && Time.time >= nextShotTime)
        {
            // Instantiate crea una copia del prefab en la posición indicada.
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);

            nextShotTime = Time.time + fireRate;
        }
    }

    // Recibe una posición y la devuelve "recortada" para que no salga de lo que ve la cámara.
    private Vector2 ClampToScreen(Vector2 position)
    {
        // orthographicSize es la mitad del alto visible; el ancho depende de la proporción (16:9).
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;
        Vector2 cameraCenter = mainCamera.transform.position;

        // Mathf.Clamp(valor, mínimo, máximo) deja el valor dentro del rango.
        position.x = Mathf.Clamp(position.x,
            cameraCenter.x - halfWidth + screenPadding,
            cameraCenter.x + halfWidth - screenPadding);

        position.y = Mathf.Clamp(position.y,
            cameraCenter.y - halfHeight + screenPadding,
            cameraCenter.y + halfHeight - screenPadding);

        return position;
    }

    // Se llama cada vez que cambia la acción Move.
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    // Se llama al pulsar (started) y al soltar (canceled) el botón de disparo.
    // ReadValueAsButton devuelve true mientras esté pulsado y false al soltarlo.
    private void OnShot(InputAction.CallbackContext ctx)
    {
        isShooting = ctx.ReadValueAsButton();
    }

}
