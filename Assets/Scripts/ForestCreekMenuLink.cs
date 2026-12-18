using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ForestCreekMenuLink : MonoBehaviour
{
    public void Play()
    {
        if (LevelProgress.IsUnlocked(2)) SceneManager.LoadScene("Level_2");
    }
}
