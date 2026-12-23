using UnityEngine;

[CreateAssetMenu(fileName = "BulletStats", menuName = "Scriptable Objects/BulletStats")]
public class BulletStats : ScriptableObject
{
    public float speed;
    public bool isDamageBuffActive;

    public int damageBuff;
}
