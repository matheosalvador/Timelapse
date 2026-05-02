using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private PlayerInputActions InputActions;
    [SerializeField] private float interactRadius = 2f;

    private void Awake(){
        InputActions = new PlayerInputActions();
        InputActions.Player.Enable();
    }
    private void Update(){
        if (InputActions.Player.Interact.triggered){
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactRadius);
            foreach (Collider2D collider in colliders){
                if (collider.TryGetComponent(out RopeInteract ropeInteract)){
                    ropeInteract.Interact();
                }
                if (collider.TryGetComponent(out LadderInteractable ladderInteract)){
                    ladderInteract.Interact();
                }
            }
        }
    }
}
