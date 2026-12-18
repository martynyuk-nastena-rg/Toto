using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Screens")]
    [SerializeField] private GameObject levelSelectScreen;
    [SerializeField] private GameObject shopScreen;
    [SerializeField] private Sprite lockedLevelSprite;

    [Header("Wallet")]
    [SerializeField] private Text coinsText;

    [Header("Legacy shop references")]
    [SerializeField] private int characterCost = 2;
    [SerializeField] private Button buyCharacterButton;
    [SerializeField] private Text buyButtonText;
    [SerializeField] private Sprite ownedButtonSprite;

    private int totalCoins;
    private readonly List<Button> shopButtons = new List<Button>();
    private readonly Dictionary<Button, int> slotByButton = new Dictionary<Button, int>();
    private readonly Dictionary<Button, Sprite> priceButtonSprites = new Dictionary<Button, Sprite>();
    private Sprite ownedButtonBackground;
    private Sprite availableLevelSprite;
    private readonly List<Button> levelButtons = new List<Button>();

    private void Start()
    {
        LoadData();
        BuildLevelButtons();
        BuildShopCards();
        OpenLevelSelect();
        UpdateUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) ResetAllProgress();
    }

    private void LoadData()
    {
        GameManager.EnsureWalletInitialized();
        totalCoins = GameManager.GetWalletBalance();
    }

    private void BuildLevelButtons()
    {
        levelButtons.Clear();
        var grid = levelSelectScreen != null ? levelSelectScreen.transform.Find("Grid") : null;
        if (grid == null) return;

        levelButtons.AddRange(grid.GetComponentsInChildren<Button>(true)
            .Where(button => button.transform.parent == grid)
            .OrderBy(button => button.transform.GetSiblingIndex()));
        if (levelButtons.Count > 0 && levelButtons[0].image != null)
            availableLevelSprite = levelButtons[0].image.sprite;

        foreach (var button in levelButtons)
        {
            var colors = button.colors;
            colors.disabledColor = Color.white;
            button.colors = colors;
        }
    }

    private void RefreshLevelButtons()
    {
        for (int i = 0; i < levelButtons.Count; i++)
        {
            var button = levelButtons[i];
            bool unlocked = LevelProgress.IsUnlocked(i + 1);
            if (button.image != null)
                button.image.sprite = unlocked ? availableLevelSprite : lockedLevelSprite;
            var label = button.GetComponentInChildren<Text>(true);
            if (label != null) label.gameObject.SetActive(unlocked);
            button.interactable = unlocked;
        }
    }

    private void BuildShopCards()
    {
        shopButtons.Clear();
        slotByButton.Clear();
        priceButtonSprites.Clear();
        if (shopScreen == null) return;

        if (ownedButtonSprite != null && ownedButtonBackground == null)
        {
            // Preserve the corners of the coin-free wooden tile when stretching it to a button.
            ownedButtonBackground = Sprite.Create(ownedButtonSprite.texture, ownedButtonSprite.rect,
                new Vector2(0.5f, 0.5f), ownedButtonSprite.pixelsPerUnit, 0,
                SpriteMeshType.FullRect, new Vector4(38f, 38f, 38f, 38f));
        }

        shopButtons.AddRange(shopScreen.GetComponentsInChildren<Button>(true)
            .Where(button => button != null && button.gameObject.name == "Btn_BuyCharacter")
            .OrderBy(button => button.transform.parent is RectTransform rect ? rect.anchoredPosition.x : button.transform.position.x));

        for (int i = 0; i < shopButtons.Count && i < 4; i++)
        {
            var button = shopButtons[i];
            slotByButton[button] = i;
            if (button.image != null) priceButtonSprites[button] = button.image.sprite;
            var colors = button.colors;
            colors.disabledColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            button.colors = colors;
            CreateCardVisual(button.transform.parent, i);
        }
    }

    private void OnDestroy()
    {
        if (ownedButtonBackground != null) Destroy(ownedButtonBackground);
    }

    private static void StyleShopText(Text text, int fontSize, int minimumSize)
    {
        text.fontStyle = FontStyle.Bold;
        text.fontSize = fontSize;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = minimumSize;
        text.resizeTextMaxSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.91f, 0.72f, 1f);
        text.raycastTarget = false;

        var outline = text.GetComponent<Outline>();
        if (outline == null) outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.16f, 0.075f, 0.035f, 1f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
    }

    private void CreateCardVisual(Transform card, int index)
    {
        if (card == null) return;

        Transform frame = card.Find("ShopHeroPortraitFrame");
        if (frame == null)
        {
            var frameObject = new GameObject("ShopHeroPortraitFrame", typeof(RectTransform), typeof(RectMask2D));
            frameObject.transform.SetParent(card, false);
            frame = frameObject.transform;
            frame.SetAsFirstSibling();
            var frameRect = (RectTransform)frame;
            frameRect.anchorMin = new Vector2(0.06f, 0.02f);
            frameRect.anchorMax = new Vector2(0.94f, 0.95f);
            frameRect.offsetMin = Vector2.zero;
            frameRect.offsetMax = Vector2.zero;
        }

        Transform portraitTransform = frame.Find("ShopHeroPortrait");
        if (portraitTransform == null)
        {
            var imageObject = new GameObject("ShopHeroPortrait", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imageObject.transform.SetParent(frame, false);
            portraitTransform = imageObject.transform;
        }

        var portrait = portraitTransform.GetComponent<Image>();
        portrait.preserveAspect = true;
        portrait.raycastTarget = false;
        portrait.color = Color.white;
        SetShopPortrait(portrait, index);
    }

    private static void SetShopPortrait(Image portrait, int index)
    {
        var sprite = CharacterSkinCatalog.GetPortrait(index);
        portrait.sprite = sprite;
        var rect = portrait.rectTransform;
        var frame = rect.parent as RectTransform;
        if (sprite == null || frame == null || sprite.rect.height <= 0f) return;

        float aspect = sprite.rect.width / sprite.rect.height;
        if (aspect <= 0f || frame.rect.width <= 0f || frame.rect.height <= 0f) return;

        // Keep the previous portrait size while extending the frame behind the button.
        float fullHeight = Mathf.Min(frame.rect.height * 1.55f, frame.rect.width / aspect);
        float height = Mathf.Min(frame.rect.height * (0.73f / 0.93f) * 1.55f, frame.rect.width / aspect);
        float topInset = frame.rect.height * 0.06f;
        if (index == CharacterSkinCatalog.Chernysh)
        {
            height *= 0.60f;
            topInset += (fullHeight - height) * 0.5f;
        }
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        float horizontalOffset = index == CharacterSkinCatalog.Toto ? frame.rect.width * 0.04f : 0f;
        rect.anchoredPosition = new Vector2(horizontalOffset, -topInset);
        rect.sizeDelta = new Vector2(height * aspect, height);
        rect.localScale = Vector3.one;
    }

    public void UpdateUI()
    {
        if (coinsText != null) coinsText.text = totalCoins.ToString();

        for (int i = 0; i < shopButtons.Count && i < 4; i++)
        {
            var button = shopButtons[i];
            bool owned = CharacterSkinCatalog.IsOwned(i);
            bool selected = CharacterSkinCatalog.GetSelectedCharacter() == i;
            int cost = CharacterSkinCatalog.GetCost(i);
            var label = button.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.text = owned ? (selected ? "Выбран" : "Выбрать") : "Купить " + cost;
                StyleShopText(label, 24, 16);
                var rect = label.rectTransform;
                rect.anchorMin = owned ? new Vector2(0.12f, 0.10f) : new Vector2(0.34f, 0.10f);
                rect.anchorMax = new Vector2(0.88f, 0.90f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            if (button.image != null && priceButtonSprites.TryGetValue(button, out var priceSprite))
            {
                bool useOwnedBackground = owned && ownedButtonBackground != null;
                button.image.sprite = useOwnedBackground ? ownedButtonBackground : priceSprite;
                button.image.type = useOwnedBackground ? Image.Type.Sliced : Image.Type.Simple;
                button.image.pixelsPerUnitMultiplier = useOwnedBackground ? 3f : 1f;
            }
            button.interactable = owned || totalCoins >= cost;

            var portrait = button.transform.parent != null
                ? button.transform.parent.Find("ShopHeroPortraitFrame/ShopHeroPortrait")?.GetComponent<Image>()
                : null;
            if (portrait != null) SetShopPortrait(portrait, i);
        }

        if (buyCharacterButton != null && shopButtons.Count == 0)
        {
            bool owned = CharacterSkinCatalog.IsOwned(CharacterSkinCatalog.RabbitSkin);
            if (buyButtonText != null) buyButtonText.text = owned ? "Выбрать" : "Купить: " + characterCost + " монет";
            buyCharacterButton.interactable = owned || totalCoins >= characterCost;
        }
    }

    public void OpenShop()
    {
        if (levelSelectScreen != null) levelSelectScreen.SetActive(false);
        if (shopScreen != null) shopScreen.SetActive(true);
        UpdateUI();
    }

    public void OpenLevelSelect()
    {
        if (shopScreen != null) shopScreen.SetActive(false);
        if (levelSelectScreen != null) levelSelectScreen.SetActive(true);
        RefreshLevelButtons();
        UpdateUI();
    }

    public void BuyCharacter()
    {
        int slot = GetInvokedSlot();
        if (slot < 0 || slot > CharacterSkinCatalog.BearSkin) slot = CharacterSkinCatalog.RabbitSkin;

        if (!CharacterSkinCatalog.IsOwned(slot))
        {
            int cost = CharacterSkinCatalog.GetCost(slot);
            if (totalCoins < cost) return;
            totalCoins -= cost;
            GameManager.SetWalletBalance(totalCoins);
            CharacterSkinCatalog.SetOwned(slot);
        }

        PlayerPrefs.SetInt("SelectedPlayableCharacter", slot);
        PlayerPrefs.Save();
        UpdateUI();
    }

    private int GetInvokedSlot()
    {
        var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected != null)
        {
            var selectedButton = selected.GetComponent<Button>() ?? selected.GetComponentInParent<Button>();
            if (selectedButton != null && slotByButton.TryGetValue(selectedButton, out int slot))
                return slot;
        }

        if (buyCharacterButton != null && slotByButton.TryGetValue(buyCharacterButton, out int fallbackSlot))
            return fallbackSlot;
        return -1;
    }

    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteKey("PlayerCoins");
        PlayerPrefs.DeleteKey("PlayerCoinsWalletInitialized");
        PlayerPrefs.DeleteKey("CharacterBought_2");
        PlayerPrefs.DeleteKey("CharacterBought_Rabbit");
        PlayerPrefs.DeleteKey("CharacterBought_Bear");
        PlayerPrefs.DeleteKey("SelectedPlayableCharacter");
        LevelProgress.Reset();
        PlayerPrefs.Save();
        LoadData();
        RefreshLevelButtons();
        UpdateUI();
    }

    public void PlayLevel1()
    {
        if (LevelProgress.IsUnlocked(1)) SceneManager.LoadScene("Level_1");
    }

    public void PlayLevel3()
    {
        if (LevelProgress.IsUnlocked(3)) SceneManager.LoadScene("Level_3");
    }
}
