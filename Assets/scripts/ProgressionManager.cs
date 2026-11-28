using PurrNet;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ProgressionManager : NetworkBehaviour
{
    [SerializeField]
    MilestoneDefinition[] milestones;

    readonly SyncDictionary<string, int> _taskCountState = new(ownerAuth:false);
    readonly SyncHashSet<string> _completedMilestones = new(ownerAuth: false);

    // Initializes the mini game completion. 
    protected override void OnSpawned() 
    {
        _taskCountState.onChanged += EvaluateMilestonesOnTaskCountChanged;

        if (!isServer)
            return;

        // Initialize the task count.
        foreach (var milestone in milestones) 
        {
            foreach (var miniGame in milestone.tasks) 
            {
                if (!_taskCountState.ContainsKey(miniGame.id)) 
                {
                    _taskCountState.Add(miniGame.id, 0);
                }
            }
        }
    }

    // Updates a given mini game completion status. 
    public void ReportMiniGameSucess(MiniGameDefinition miniGame, int amount = 1) 
    {
        Debug.Log($"Progress triggered. TaskId: {miniGame.id}, currentValue: {_taskCountState[miniGame.id]}, increaseBy:{amount}");
        if (!isServer)
        {
            ReportProgressRpc(miniGame.id, amount);
        }
        else 
        {
            ApplyProgress(miniGame.id, amount);
        }
    }

    // Returns whether the provided milestone has been completed. 
    public bool IsMilestoneComplete(MilestoneDefinition milestone) 
    {
        return _completedMilestones.Contains(milestone.id);
    }

    [ServerRpc(requireOwnership: false)]
    void ReportProgressRpc(string taskId, int amount) 
    {
        ApplyProgress(taskId, amount);
    }

    // Updates the synchronized variables
    private void ApplyProgress(string taskId, int amount)
    {
        if (_taskCountState.TryGetValue(taskId, out int currentCount))
        {
            _taskCountState[taskId] += amount;
            Debug.Log($"Rpc logged: {_taskCountState[taskId]}");
        }
    }

    private void EvaluateMilestonesOnTaskCountChanged(SyncDictionaryChange<string, int> change) 
    {
        foreach (var milestone in milestones) 
        {
            if (_completedMilestones.Contains(milestone.id))
                continue;
            
            bool isMilestoneComplete = true;
            foreach (var miniGame in milestone.tasks) 
            {
                // If the one of the tasks is incomplete, then the milestone is not reached. 
                if (isMilestoneComplete && _taskCountState[miniGame.id] < miniGame.requiredCount) 
                {
                    isMilestoneComplete = false;
                }
            }

            if (isMilestoneComplete) 
            {
                _completedMilestones.Add(milestone.id);
                Debug.Log($"Milestone complete: {milestone.id}");
            }
                
        }
    }

}
