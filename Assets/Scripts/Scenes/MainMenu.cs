using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scenes
{
    public class MainMenu : MonoBehaviour
    {
        public void PlayerGame()
        {
            SceneManager.LoadScene(1);
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
