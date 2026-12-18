using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    public Image displayImage;
    public Sprite[] introSprites;
    public string firstLevelScene;

    private int currentSlide = 0;

    void Start()
    {
        if (introSprites.Length > 0 && displayImage != null)
        {
            displayImage.sprite = introSprites[0];
        }
    }

    public void OnScreenClick()
    {
        currentSlide++;

        if (currentSlide < introSprites.Length)
        {
            displayImage.sprite = introSprites[currentSlide];
        }
        else
        {
            SceneManager.LoadScene(firstLevelScene);
        }
    }
}