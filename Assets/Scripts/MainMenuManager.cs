using UnityEngine;
using UnityEngine.SceneManagement; // مكتبة ضرورية للانتقال بين المشاهد

public class MainMenuManager : MonoBehaviour
{
    // اكتب هنا اسم مشهد لعبتك بالضبط كما هو في نافذة المشروع
    public string gameSceneName = "GameLevel";

    public void PlayGame()
    {
        // تحميل مشهد اللعبة
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!"); // لن يعمل في المحرر، لكنه يعمل في اللعبة النهائية
        Application.Quit();
    }
}