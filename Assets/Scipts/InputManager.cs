using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Board board;

    public float minimumSwipeDistance = 50f;

    private Vector2 touchStartPosition;
    private bool touchStarted = false;

    void Update()
    {
        if (board == null)
            return;

        if (!board.CanTakeInput())
            return;

        if (Touchscreen.current != null)
        {
            HandleTouch();
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition =
                Mouse.current.position.ReadValue();

            board.HandlePCInput(
                mousePosition
            );
        }
    }

    void HandleTouch()
    {
        if (Touchscreen.current
            .primaryTouch
            .press
            .wasPressedThisFrame)
        {
            touchStartPosition =
                Touchscreen.current
                    .primaryTouch
                    .position
                    .ReadValue();

            touchStarted = true;
        }

        if (Touchscreen.current
            .primaryTouch
            .press
            .wasReleasedThisFrame &&
            touchStarted)
        {
            Vector2 touchEndPosition =
                Touchscreen.current
                    .primaryTouch
                    .position
                    .ReadValue();

            Vector2 swipe =
                touchEndPosition -
                touchStartPosition;

            if (swipe.magnitude >=
                minimumSwipeDistance)
            {
                board.HandleSwipeInput(
                    touchStartPosition,
                    swipe
                );
            }

            touchStarted = false;
        }
    }
}