using UnityEngine;

[CreateAssetMenu(fileName = "ChipConfig", menuName = "Configs/ChipConfig")]
public class ChipConfig : ScriptableObject
{
    [SerializeField] private float moveSpeed;
    
    public float MoveSpeed => moveSpeed;
}