using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Scriptable Objects/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    public int maxHealth; // 3
    public float speed; // 10

    public bool doubledamage; // false
}
