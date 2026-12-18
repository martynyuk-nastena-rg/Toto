using UnityEngine;

public sealed class Level3Hazard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<CharacterController2D>() != null)
            Level3Controller.Instance?.Lose();
    }
}
