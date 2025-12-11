using UnityEngine;

public class DeleteSave : MonoBehaviour
{
    public void DeleteSavee()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
