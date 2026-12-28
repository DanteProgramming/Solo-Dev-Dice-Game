using UnityEngine;
using UnityEngine.InputSystem;

namespace HighRoller.Blackwater
{
    /// <summary>Optional inspection rig for the standalone environment scene only.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class LoungeWalkthrough : MonoBehaviour
    {
        [SerializeField] Transform eyes;
        float pitch;
        float fallSpeed;
        bool looking;

        void Start() => pitch = Mathf.DeltaAngle(0, eyes.localEulerAngles.x);

        void SetLook(bool active)
        {
            looking = active;
            Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !active;
        }

        void OnDisable() { if (looking) SetLook(false); }
        void OnApplicationFocus(bool focus) { if (!focus && looking) SetLook(false); }

        void Update()
        {
            var mouse = Mouse.current;
            var keys = Keyboard.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame) SetLook(true);
            if (keys != null && keys.escapeKey.wasPressedThisFrame) SetLook(false);
            if (looking && mouse != null)
            {
                var delta = mouse.delta.ReadValue() * .105f;
                transform.Rotate(0, delta.x, 0);
                pitch = Mathf.Clamp(pitch - delta.y, -84, 84);
                eyes.localRotation = Quaternion.Euler(pitch, 0, 0);
            }

            var move = Vector3.zero;
            if (keys != null)
            {
                if (keys.wKey.isPressed) move += transform.forward;
                if (keys.sKey.isPressed) move -= transform.forward;
                if (keys.aKey.isPressed) move -= transform.right;
                if (keys.dKey.isPressed) move += transform.right;
            }
            var body = GetComponent<CharacterController>();
            fallSpeed = body.isGrounded ? -2f : Mathf.Max(-20f, fallSpeed - 14f * Time.deltaTime);
            body.Move((move.normalized * 2.45f + Vector3.up * fallSpeed) * Time.deltaTime);
        }
    }
}
