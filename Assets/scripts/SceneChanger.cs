using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenecChanger : MonoBehaviour
{
    public void ChangeScene()
    {
        SceneManager.LoadScene("Start");
}
}
