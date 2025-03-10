using UnityEditor.Animations;
using UnityEngine;

[CreateAssetMenu(fileName = "New Hamster", menuName = "Hamsters/Hamster Data")]
public class HamsterData : ScriptableObject
{
    [Header("기본 정보")]
    public string hamsterName;
    public int hamsterID;
    public AnimatorController animatorController;
    public AnimatorOverrideController animatorOverrideController;
}