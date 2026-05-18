using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
public class PlayerInputHandler : MonoBehaviour
{
    private PlayerController controller;
    [SerializeField] private InputActionAsset inputActions;

    private InputAction moveAction;
    private InputAction interactAction;
    private InputAction spiritSightAction;
    private InputAction fastMoveAction;
    private InputAction menuAction;

    [SerializeField] private InputActionReference moveActionRef;
    [SerializeField] private InputActionReference interactActionRef;
    [SerializeField] private InputActionReference spiritSightActionRef;
    [SerializeField] private InputActionReference fastMoveActionRef;
    [SerializeField] private InputActionReference menuActionRef;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        SetupInputActions();
    }

    void SetupInputActions()
    {
        if (inputActions == null)
        {
            inputActions = Resources.Load<InputActionAsset>("InputSystem_Actions");
        }

        if (inputActions != null)
        {
            var gameplayMap = inputActions.FindActionMap("Gameplay");
            if (gameplayMap != null)
            {
                moveAction = gameplayMap.FindAction("Move");
                interactAction = gameplayMap.FindAction("Interact");
                spiritSightAction = gameplayMap.FindAction("SpiritSight");
                fastMoveAction = gameplayMap.FindAction("FastMove");
                menuAction = gameplayMap.FindAction("Menu");
            }
        }

        if (moveAction == null && moveActionRef != null)
            moveAction = moveActionRef.action;
        if (interactAction == null && interactActionRef != null)
            interactAction = interactActionRef.action;
        if (spiritSightAction == null && spiritSightActionRef != null)
            spiritSightAction = spiritSightActionRef.action;
        if (fastMoveAction == null && fastMoveActionRef != null)
            fastMoveAction = fastMoveActionRef.action;
        if (menuAction == null && menuActionRef != null)
            menuAction = menuActionRef.action;

        if (moveAction != null)
            moveAction.performed += controller.OnMove;
        if (interactAction != null)
            interactAction.performed += controller.HandleInteract;
        if (spiritSightAction != null)
            spiritSightAction.performed += controller.OnSpiritSight;
        if (fastMoveAction != null)
            fastMoveAction.performed += controller.OnFastMove;

        if (moveAction != null)
            moveAction.canceled += ctx => controller.OnMove(ctx);
        if (fastMoveAction != null)
            fastMoveAction.canceled += ctx => controller.OnFastMove(ctx);
    }

    void OnEnable()
    {
        EnableGameplayInput();
    }

    void OnDisable()
    {
        DisableAllInput();
    }

    public void EnableGameplayInput()
    {
        inputActions?.FindActionMap("Gameplay")?.Enable();
    }

    public void DisableAllInput()
    {
        inputActions?.FindActionMap("Gameplay")?.Disable();
    }

    public void EnableMenuInput()
    {
        inputActions?.FindActionMap("Menu")?.Enable();
    }

    public void DisableMenuInput()
    {
        inputActions?.FindActionMap("Menu")?.Disable();
    }
}