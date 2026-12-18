using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Level3Controller : MonoBehaviour
{
    public static Level3Controller Instance { get; private set; }

    [SerializeField] private CharacterController2D toto;
    [SerializeField] private CharacterController2D chernysh;
    [SerializeField] private BoxCollider2D exitZone;
    [SerializeField] private GameObject winPanel;

    private bool finished;
    private bool totoReachedExit;
    private bool chernyshReachedExit;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void FixedUpdate()
    {
        if (finished || toto == null || chernysh == null) return;

        if (toto.transform.position.y < -5.2f || chernysh.transform.position.y < -5.2f)
        {
            Lose();
            return;
        }

        if (exitZone == null || winPanel == null) return;
        if (!totoReachedExit) totoReachedExit = Touches(toto);
        if (!chernyshReachedExit) chernyshReachedExit = Touches(chernysh);
        if (!totoReachedExit || !chernyshReachedExit) return;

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

    private bool Touches(CharacterController2D character)
    {
        var characterCollider = character.GetComponent<Collider2D>();
        return characterCollider != null && characterCollider.enabled &&
               exitZone.bounds.Intersects(characterCollider.bounds);
    }

    public void Lose()
    {
        if (finished) return;
        finished = true;
        if (GameManager.Instance != null) GameManager.Instance.ResetLevelCoins();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
    }
}
