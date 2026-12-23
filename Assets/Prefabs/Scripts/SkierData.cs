using UnityEngine;

// Лаба 5: Scriptable Object з базовими характеристиками лижника
[CreateAssetMenu(fileName = "Skier", menuName = "Game Data/Skier")]
public class SkierData : ScriptableObject
{
    public string displayName = "Skier";
    public float startSpeed = 12f;
    public float torque = 8f;
    public float minSpeed = 6f;
    public float maxSpeed = 22f;
    public float speedChange = 8f;
}
