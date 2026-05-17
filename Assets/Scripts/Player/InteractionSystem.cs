using UnityEngine;
using System.Collections.Generic;

public class InteractionSystem : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float interactionRange = 1.5f;
    [SerializeField] private LayerMask interactableLayer;

    private PlayerController player;
    private IInteractable currentTarget;
    private readonly List<IInteractable> targetsInRange = new List<IInteractable>();

    public IInteractable CurrentTarget => currentTarget;

    void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    void Start()
    {
        player.OnInteract += TryInteract;
    }

    void Update()
    {
        FindBestTarget();
        UpdateInteractionPrompt();
    }

    void FindBestTarget()
    {
        targetsInRange.Clear();
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRange, interactableLayer);

        IInteractable best = null;
        float bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out IInteractable interactable))
            {
                if (!interactable.CanInteract()) continue;
                targetsInRange.Add(interactable);
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = interactable;
                }
            }
        }

        if (best != currentTarget)
        {
            currentTarget = best;
        }
    }

    void TryInteract()
    {
        if (currentTarget == null || !currentTarget.CanInteract()) return;
        currentTarget.Interact(player);
    }

    void UpdateInteractionPrompt()
    {
        if (currentTarget != null && currentTarget.CanInteract())
        {
            EventBus.Publish(new InteractionPromptChanged(true, currentTarget.GetInteractionPrompt()));
        }
        else
        {
            EventBus.Publish(new InteractionPromptChanged(false, ""));
        }
    }

    public IInteractable[] GetTargetsInRange() => targetsInRange.ToArray();

    public void ForceInteract(IInteractable target)
    {
        if (target.CanInteract())
            target.Interact(player);
    }
}

public interface IInteractable
{
    void Interact(PlayerController player);
    bool CanInteract();
    string GetInteractionPrompt();
}

public struct InteractionPromptChanged
{
    public bool show;
    public string prompt;
    public InteractionPromptChanged(bool show, string prompt)
    {
        this.show = show;
        this.prompt = prompt;
    }
}