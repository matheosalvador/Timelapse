using UnityEngine;
using UnityEngine.InputSystem;

public class SwapWeapon : MonoBehaviour
{
    private PlayerInputActions InputActions;
    public GameObject weapon;
    private SpriteRenderer weaponSpriteRenderer;
    private Bow bow;
    private Gun gun;
    private Raygun raygun;
    public GameObject player;

    void Awake(){
        InputActions = new PlayerInputActions();
        bow = player.GetComponent<Bow>();
        gun = player.GetComponent<Gun>();
        raygun = player.GetComponent<Raygun>();
        weaponSpriteRenderer = weapon.GetComponent<SpriteRenderer>();
    }

    void OnEnable(){
        InputActions.Player.Enable();

        // On s'abonne aux événements
        InputActions.Player.Bow.performed += ctx => SelectWeapon("proto bow");
        InputActions.Player.Gun.performed += ctx => SelectWeapon("gun");
        InputActions.Player.Raygun.performed += ctx => SelectWeapon("raygun");
    }

    void OnDisable(){
        InputActions.Player.Disable();

        // On se désabonne
        InputActions.Player.Bow.performed -= ctx => SelectWeapon("proto bow");
        InputActions.Player.Gun.performed -= ctx => SelectWeapon("gun");
        InputActions.Player.Raygun.performed -= ctx => SelectWeapon("raygun");
    }

    void Start(){
        SelectWeapon("None");
        weaponSpriteRenderer.enabled = false;
    }

    void SelectWeapon(string weaponName){
        if (weaponName == "None"){
            weaponSpriteRenderer.enabled = false;
        } else {
            weaponSpriteRenderer.enabled = true;
            weaponSpriteRenderer.sprite = Resources.Load<Sprite>("Items/" + weaponName);
            
        }
        bow.enabled = (weaponName == "proto bow");
        gun.enabled = (weaponName == "gun");
        raygun.enabled = (weaponName == "raygun");
    }
}
