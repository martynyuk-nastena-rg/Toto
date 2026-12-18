using System.Collections.Generic;
using UnityEngine;

public sealed class LevelFinish : MonoBehaviour
{
    [SerializeField] private CharacterController2D toto;
    [SerializeField] private CharacterController2D chernysh;
    [SerializeField] private GameObject winPanel;

    private readonly HashSet<CharacterController2D> playersAtExit = new HashSet<CharacterController2D>();
    private bool finished;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (finished) return;

        var character = other.GetComponentInParent<CharacterController2D>();
        if (character == null || (character != toto && character != chernysh)) return;

        playersAtExit.Add(character);
        TryFinish();
    }

    private void TryFinish()
    {
        if (toto == null || chernysh == null || winPanel == null ||
            !playersAtExit.Contains(toto) || !playersAtExit.Contains(chernysh))
            return;

        finished = true;
        LevelProgress.CompleteCurrentLevel();
        if (GameManager.Instance != null)
            GameManager.Instance.BankLevelCoins();

        if (CharacterSwitchManager.Instance != null)
            CharacterSwitchManager.Instance.enabled = false;

        toto.SetActive(false);
        chernysh.SetActive(false);
        winPanel.transform.SetAsLastSibling();
        winPanel.SetActive(true);
    }
}
