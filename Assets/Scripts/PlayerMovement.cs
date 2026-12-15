using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Walks the player in the direction the camera is facing.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Tooltip("The input action that moves the player.")]
    [SerializeField] private InputActionReference _moveAction;

    [Tooltip("How fast the player walks, in meters per second.")]
    [SerializeField] private float _walkSpeed = 3f;

    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector2 input = _moveAction.action.ReadValue<Vector2>();

        // Flatten the camera's facing onto the ground, so looking up or down
        // doesn't slow the player or push them into the floor.
        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.y + right * input.x;
        _characterController.SimpleMove(direction * _walkSpeed);
    }
}