using PurrNet;
using System;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class DoorButton : Interactable
{
    [SerializeField]
    private NetworkAnimator _door;

    [SerializeField]
    private MilestoneDefinition _milestone;

    [SerializeField]
    private ProgressionManager _progressionManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Not Implemented
    }

    protected override void Interact() 
    {
        bool isOpen = _door.GetBool("isOpen");

        if (_progressionManager != null && _milestone != null && !_progressionManager.IsMilestoneComplete(_milestone)) 
        {
            return;
            //TODO add some feedback to indicate the button cannot be pushed. 
        }

        RequestToggleDoorServerRpc(isOpen);
        Debug.Log($"Interacted with {gameObject.name}: Setting isOpen = {isOpen}");
        base.Interact();
    }

    [ServerRpc(requireOwnership:false)]
    private void RequestToggleDoorServerRpc(bool isOpen) 
    {
        if (_progressionManager != null && _milestone != null && !_progressionManager.IsMilestoneComplete(_milestone))
        {
            return;
            //TODO add some feedback to indicate the button cannot be pushed. 
        }

        isOpen = !isOpen;
        _door.SetBool("isOpen", isOpen);
    }
}
