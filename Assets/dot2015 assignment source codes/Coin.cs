
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 1;
    [SerializeField] private AudioClip pickupSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only the player can collect a coin, and only once.
        if (collected || !other.CompareTag("Player")) return;
        collected = true;

        GameManager.Instance.AddCoins(value);

        if (pickupSound != null)
        {
            // Play at the camera so the sound is at full volume.
            AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position);
        }

        Destroy(gameObject);
    }
}
