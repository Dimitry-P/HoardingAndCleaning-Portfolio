using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class VerticalVelocity : MonoBehaviour
{
    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedForce = -2f;

    private CharacterController _controller;
    private float _verticalSpeed;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (_controller == null || !_controller.enabled)
            return;

        if (_controller.isGrounded && _verticalSpeed < 0f)
        {
            _verticalSpeed = groundedForce;
        }
        else
        {
            _verticalSpeed += gravity * Time.deltaTime;
        }

        Vector3 verticalMovement =
            Vector3.up * (_verticalSpeed * Time.deltaTime);

        _controller.Move(verticalMovement);
    }
}