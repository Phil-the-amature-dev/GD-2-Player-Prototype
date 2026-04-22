using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void SwitchScene(int i)
    {
        SceneManager.LoadScene(i);
    }

    public void Replay()
    {
        SceneManager.LoadScene(1);
    }
}
