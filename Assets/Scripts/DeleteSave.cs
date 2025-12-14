using UnityEngine;

public class DeleteSave : MonoBehaviour
{
    public void DeleteSavee()
    {
        ProgramStarter.Instance.ResetSaveData();
    }
}
