using UnityEngine;

public class CharacterSwitchManager : MonoBehaviour
{
    public static CharacterSwitchManager Instance { get; private set; }

    [Header("Characters")]
    [SerializeField] private CharacterController2D characterA;
    [SerializeField] private CharacterController2D characterB;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float cameraSmoothSpeed = 5f;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0, 1.5f, -10f);

    private int activeIndex;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        int selectedHero = CharacterSkinCatalog.GetSelectedCharacter();
        if (selectedHero == CharacterSkinCatalog.RabbitSkin || selectedHero == CharacterSkinCatalog.BearSkin)
        {
            if (characterA != null) characterA.ApplyPlayableSkin(selectedHero);
            SelectCharacter(0);
        }
        else
        {
            // Toto is the first player slot; Chernysh is the second.
            SelectCharacter(selectedHero == CharacterSkinCatalog.Chernysh ? 1 : 0);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.Q)) ToggleCharacter();
    }

    private void LateUpdate()
    {
        Transform target = activeIndex == 0 ? characterA?.transform : characterB?.transform;
        if (target == null || cameraTransform == null) return;
        Vector3 targetPos = target.position + cameraOffset;
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPos, cameraSmoothSpeed * Time.deltaTime);
    }

    public void ToggleCharacter()
    {
        SelectCharacter(activeIndex == 0 ? 1 : 0);
    }

    public void SelectCharacter(int index)
    {
        activeIndex = Mathf.Clamp(index, 0, 1);
        if (characterA != null) characterA.SetActive(activeIndex == 0);
        if (characterB != null) characterB.SetActive(activeIndex == 1);
    }

    public int GetActiveIndex() => activeIndex;
}
