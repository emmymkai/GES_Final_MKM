using UnityEngine;

/// <summary>
/// Locks and hides the mouse cursor while the game is playing.
/// </summary>
public class CursorLock : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
}
