using UnityEngine;

[CreateAssetMenu(fileName = "New Hamster", menuName = "Hamsters/Hamster Data")]
public class HamsterData : ScriptableObject
{
    [Header("기본 정보")]
    public string hamsterName;
    public int hamsterID;
    public Sprite idleImage;
    //public bool haveHeadObject;//머리 위 오브젝트가 있는지?
}