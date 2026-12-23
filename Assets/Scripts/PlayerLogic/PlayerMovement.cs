using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour, IModifiable
{
    [SerializeField] private PlayerInput playerInput;

    [SerializeField] private PlayerStats stats;

    private InputAction moveAction;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        moveAction = playerInput.actions["Move"];
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            moveInput = new Vector2(Mathf.Sign(input.x), 0f);
        }
        else if (Mathf.Abs(input.y) > 0f)
        {
            moveInput = new Vector2(0f, Mathf.Sign(input.y));
        }
        else
        {
            moveInput = Vector2.zero;
        }

        EventBus<DirectionPayload>.Raise(
            "OnFacingDirectionChanged",
            new DirectionPayload
            {
                direction = moveInput
            }
        );
    }

    private void FixedUpdate()
    {
        Vector2 delta = moveInput * stats.speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + delta);
    }

    public void ApplyMod(Operations e, float ModValue)
    {
        throw new System.NotImplementedException();
    }
}