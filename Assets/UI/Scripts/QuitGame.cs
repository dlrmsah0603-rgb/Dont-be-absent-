using UnityEditor;
using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void QuitGAME()
    {
        //EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
