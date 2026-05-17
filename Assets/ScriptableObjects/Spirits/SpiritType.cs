using UnityEngine;

[CreateAssetMenu(fileName = "SpiritType", menuName = "Banjhakri/Spirit Type")]
public class SpiritType : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public Color auraColor = Color.white;
    public bool isCorrupted;

    [Header("Fragments granted on encounter")]
    public string fragmentId;
}