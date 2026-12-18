using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ForestCreek : MonoBehaviour
{
    [SerializeField] private CharacterController2D toto, chernysh;
    [SerializeField] private BoxCollider2D exitZone;
    [SerializeField] private GameObject winPanel;

    private bool finished;
    private bool totoReachedExit;
    private bool chernyshReachedExit;

    private void Start()
    {
        if (toto == null || chernysh == null || exitZone == null || winPanel == null)
        {
            enabled = false;
            return;
        }
    }

    private static bool Touches(BoxCollider2D area, CharacterController2D toy)
    {
        if (area == null || toy == null || !area.enabled) return false;
        var characterCollider = toy.GetComponent<Collider2D>();
        return characterCollider != null && characterCollider.enabled &&
               area.bounds.Intersects(characterCollider.bounds);
    }

    private void FixedUpdate()
    {
        if (finished) return;
        if (toto.transform.position.y <= -4.8f || chernysh.transform.position.y <= -4.8f)
        {
            finished = true;
            if (GameManager.Instance != null)
                GameManager.Instance.ResetLevelCoins();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
            return;
        }

        if (!totoReachedExit) totoReachedExit = Touches(exitZone, toto);
        if (!chernyshReachedExit) chernyshReachedExit = Touches(exitZone, chernysh);
        if (!totoReachedExit || !chernyshReachedExit) return;

        finished = true;
        LevelProgress.CompleteCurrentLevel();
        if (GameManager.Instance != null)
            GameManager.Instance.BankLevelCoins();

        var controls = CharacterSwitchManager.Instance;
        if (controls != null) controls.enabled = false;
        toto.SetActive(false);
        chernysh.SetActive(false);
        winPanel.transform.SetAsLastSibling();
        winPanel.SetActive(true);
    }
}
