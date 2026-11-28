using UnityEngine;

[CreateAssetMenu(fileName = "MilestoneDefinition", menuName = "Scriptable Objects/MilestoneDefinition")]
public class MilestoneDefinition : ScriptableObject
{
    public string id;
    public MiniGameDefinition[] tasks;
}
