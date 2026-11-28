using UnityEngine;

[CreateAssetMenu(fileName = "MiniGameDefinition", menuName = "Scriptable Objects/MiniGameDefinition")]
public class MiniGameDefinition : ScriptableObject
{
    public string id;
    public string description;
    public int requiredCount = 1;
}
