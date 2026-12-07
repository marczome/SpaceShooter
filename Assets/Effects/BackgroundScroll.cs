using UnityEngine;


public class BackgroundScroll : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private Vector3 direction = Vector3.down;
    [SerializeField] private float imageHeight = 8f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // % (resto): al recorrer una imagen entera vuelve a 0 y empieza otra vez
        float offset = (speed * Time.time) % imageHeight;
        transform.position = startPosition + direction * offset;
    }
}