using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private PlayerInputActions InputActions;

    private void Awake(){
        InputActions = new PlayerInputActions();
        InputActions.Player.Enable();
    }
    private void Update(){
        if (InputActions.Player.Interact.triggered){
            float interactRadius = 2f;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactRadius);
            foreach (Collider2D collider in colliders){
                if (collider.TryGetComponent(out LadderInteractable ladderInteractable)){
                    ladderInteractable.Interact();
                }
            }
        }
    }
}
