using UnityEngine;
using UnityEngine.InputSystem;


// Obliga a que el GameObject tenga un Rigidbody2D: si no lo tiene, Unity lo añade solo.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{

    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    // Margen respecto al borde de la pantalla para que la nave no quede cortada.
    [SerializeField] private float screenPadding = 0.5f;

    [Space]
    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference shot;
    [SerializeField] private InputActionReference bomb;

    [Space]
    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float fireRate = 0.2f;


    private Rigidbody2D rb2D;    
    private Camera mainCamera;    
    private Vector2 rawMovement; 
    private bool isShooting;      
    private float nextShotTime;   


    // Awake: se ejecuta una sola vez al crear el objeto. 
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
        Vector2 targetPosition = rb2D.position + rawMovement * speed * Time.fixedDeltaTime;

        rb2D.MovePosition(ClampToScreen(targetPosition));
    }

    // Update: se ejecuta una vez por frame
    private void Update()
    {
        if (isShooting && Time.time >= nextShotTime)
        {

            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            AudioManager.Instance.PlayShot();
            nextShotTime = Time.time + fireRate;
        }
    }

    private Vector2 ClampToScreen(Vector2 position)
    {
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;
        Vector2 cameraCenter = mainCamera.transform.position;

        position.x = Mathf.Clamp(position.x,
            cameraCenter.x - halfWidth + screenPadding,
            cameraCenter.x + halfWidth - screenPadding);

        position.y = Mathf.Clamp(position.y,
            cameraCenter.y - halfHeight + screenPadding,
            cameraCenter.y + halfHeight - screenPadding);

        return position;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext ctx)
    {
        isShooting = ctx.ReadValueAsButton();
    }

}
