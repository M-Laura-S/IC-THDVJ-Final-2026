
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterStats", menuName = "Game/Character Stats")]
public class CharacterStats : ScriptableObject
{
    public int maxHealth = 3;
    public float movementSpeed = 6f;
    public float jumpHeight = 2f;
}

