using UnityEngine;

[CreateAssetMenu(fileName = "MayaData", menuName = "Banjhakri/Villager Data/Maya")]
public class MayaVillagerData : VillagerData
{
    [Header("Maya-specific")]
    public bool isMaya = true;
    public string notes = "First villager. Emotional anchor of the village.";
}