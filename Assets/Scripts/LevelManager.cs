using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadNextLevel()
    {
        string current = SceneManager.GetActiveScene().name;
        int next = current == "Level_1" ? 2 : current == "Level_2" ? 3 : 0;
        if (LevelProgress.IsUnlocked(next)) SceneManager.LoadScene("Level_" + next);
    }
}

public static class LevelProgress
{
    private const string UnlockedKey = "HighestUnlockedLevel";

    public static bool IsUnlocked(int level)
    {
        int highest = Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), 1, 3);
        return level >= 1 && level <= 3 && level <= highest;
    }

    public static void CompleteCurrentLevel()
    {
        string scene = SceneManager.GetActiveScene().name;
        int current = scene == "Level_1" ? 1 : scene == "Level_2" ? 2 : scene == "Level_3" ? 3 : 0;
        if (!IsUnlocked(current) || current >= 3 || IsUnlocked(current + 1)) return;

        PlayerPrefs.SetInt(UnlockedKey, current + 1);
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
    }
}
