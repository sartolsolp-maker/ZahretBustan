using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zahret
{
    public class GameBootstrap : MonoBehaviour
    {
        void Start()
        {
            Application.targetFrameRate = SaveSystem.Data.targetFps;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
