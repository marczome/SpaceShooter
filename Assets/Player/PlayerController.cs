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


    private Rigidbody2D rb2D;    
    private Camera mainCamera;    
    private Vector2 rawMovement;  // Dirección que marca el jugador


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
    }

    private void FixedUpdate()
    {
        // Nueva posición = posición actual + dirección * velocidad * tiempo 
        Vector2 targetPosition = rb2D.position + rawMovement * speed * Time.fixedDeltaTime;

        // Movemos el Rigidbody a esa posición
        rb2D.MovePosition(ClampToScreen(targetPosition));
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

    // ---------- CALLBACKS DE INPUT ----------

    // Se llama cada vez que cambia la acción Move.
    // ctx (contexto) trae la información de la pulsación; leemos su valor como Vector2.
    // Al soltar las teclas (canceled) llega (0,0) y la nave se detiene.
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

}
