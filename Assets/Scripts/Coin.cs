using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Значение монеты")]
    [SerializeField] private int value = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.GetComponent<CharacterController2D>() != null)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoins(value);
            }
            Destroy(gameObject);
        }
    }
}