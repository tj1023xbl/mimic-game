using PurrNet;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class DoorButton : Interactable
{
    [SerializeField]
    private NetworkAnimator _door;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Not Implemented
    }

    // Update is called once per frame
    void Update()
    {
        // Not Implemented
    }

    protected override void Interact() 
    {
        bool isOpen = _door.GetBool("isOpen");

        RequestToggleDoorServerRpc(isOpen);

        Debug.Log($"Interacted with {gameObject.name}: Setting isOpen = {isOpen}");
        base.Interact();
    }

    [ServerRpc(requireOwnership:false)]
    private void RequestToggleDoorServerRpc(bool isOpen) 
    {
        isOpen = !isOpen;
        _door.SetBool("isOpen", isOpen);
    }
}
