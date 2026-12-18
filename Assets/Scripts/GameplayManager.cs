using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    // Метод для кнопки рестарта
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Метод выхода в меню
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Заготовка под следующий уровень (пока пустая/неактивная)
    public void LoadNextLevel()
    {
        Debug.Log("Следующий уровень пока в разработке!");
    }
}