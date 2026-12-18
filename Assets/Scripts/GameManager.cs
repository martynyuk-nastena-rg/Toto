using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private const string PlayerCoinsKey = "PlayerCoins";
    private const string WalletInitializedKey = "PlayerCoinsWalletInitialized";

    [Header("Level coin display")]
    [SerializeField] private Text legacyCoinsText;
    [SerializeField] private TextMeshProUGUI tmpCoinsText;

    private int coinsCount;
    private bool levelCoinsBanked;

    private void Awake()
    {
        EnsureWalletInitialized();

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();
    }

    public static void EnsureWalletInitialized()
    {
        // The old menu seeded 10 free coins. Clear that legacy default once.
        if (PlayerPrefs.GetInt(WalletInitializedKey, 0) == 1) return;

        PlayerPrefs.SetInt(PlayerCoinsKey, 0);
        PlayerPrefs.SetInt(WalletInitializedKey, 1);
        PlayerPrefs.Save();
    }

    public static int GetWalletBalance()
    {
        EnsureWalletInitialized();
        return Mathf.Max(0, PlayerPrefs.GetInt(PlayerCoinsKey, 0));
    }

    public static void SetWalletBalance(int amount)
    {
        EnsureWalletInitialized();
        PlayerPrefs.SetInt(PlayerCoinsKey, Mathf.Max(0, amount));
        PlayerPrefs.Save();
    }

    public void AddCoins(int amount)
    {
        coinsCount += Mathf.Max(0, amount);
        UpdateUI();
    }

    public void BankLevelCoins()
    {
        if (levelCoinsBanked) return;

        SetWalletBalance(GetWalletBalance() + Mathf.Max(0, coinsCount));
        levelCoinsBanked = true;
    }

    public void ResetLevelCoins()
    {
        coinsCount = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        string textValue = "\u041C\u043E\u043D\u0435\u0442\u044B: " + coinsCount;

        if (legacyCoinsText != null)
            legacyCoinsText.text = textValue;

        if (tmpCoinsText != null)
            tmpCoinsText.text = textValue;
    }
}
