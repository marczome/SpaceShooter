using UnityEngine;

// UE: Enumeration creada en el Content Browser
public enum PowerUpType
{
    Health,
    Weapon,
    Shield,
    Bomb
}

[RequireComponent(typeof(Rigidbody2D))]
public class PowerUp : MonoBehaviour
{
    [SerializeField] private PowerUpType type;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float shieldDuration = 8f;
    // Si nadie lo coge, desaparece
    [SerializeField] private float lifetime = 8f;

    private void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        // UE: Switch on Enum + Cast To BP_Player
        switch (type)
        {
            case PowerUpType.Health:
                other.GetComponent<PlayerHealth>().Heal(1);
                break;

            case PowerUpType.Weapon:
                other.GetComponent<PlayerController>().UpgradeWeapon();
                break;

            case PowerUpType.Shield:
                other.GetComponent<PlayerHealth>().ActivateShield(shieldDuration);
                break;

            case PowerUpType.Bomb:
                other.GetComponent<PlayerBomb>().AddBomb();
                break;
        }

        AudioManager.Instance.PlayPowerUp();
        Destroy(gameObject);
    }
}