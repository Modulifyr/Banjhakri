using UnityEngine;
using UnityEditor;

public class ShamanGenerator
{
    [MenuItem("Banjhakri/Generate Shamans")]
    public static void Generate()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Spirits"))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Spirits");
        }

        CreateShaman("Aarav", "Aarav", "Central Nepal highlands", "Hindu-animist tradition",
            "Balanced across every stat. The intended first experience. He is protective, quietly determined, and deeply empathetic.",
            "Village bond", "Survivors from his home region arrive on the plateau slightly earlier.",
            3, 3, 3, 3, 3, new[] { "Earth" }, "Earth / Memory", ShamanPlaystyle.Balanced, new Color(0.2f, 0.6f, 0.3f));

        CreateShaman("Sita", "Sita", "Terai jungle lowlands", "Tharu forest tradition",
            "Excels at hunting, scouting, and staying unseen. Poor at spell development. Quiet, observational, deeply connected to animals.",
            "Silent step", "Movement never increases detection visibility.",
            5, 2, 2, 3, 5, new[] { "Beast" }, "Beast / Wind", ShamanPlaystyle.Stealth, new Color(0.1f, 0.4f, 0.8f));

        CreateShaman("Dawa", "Dawa", "High Himalayas, Mustang", "Buddhist-Bon tradition",
            "Slow but the most powerful spellcaster. Finds the Banjhakri's training intellectually fascinating. Methodical, philosophical, patient.",
            "Scholar's mind", "When a forge experiment fails, 50% of the spirit power cost is refunded.",
            2, 5, 3, 4, 2, new[] { "Memory" }, "Wind / Memory", ShamanPlaystyle.SpellMastery, new Color(0.8f, 0.5f, 0.1f));

        CreateShaman("Prem", "Prem", "Western Nepal, Karnali", "Ancient healer-priest lineage",
            "The hardest character to keep hidden. Lowest combat power. Highest faith ceiling. Warm, patient, unhurried.",
            "Gentle presence", "The faith pause duration when a villager sees him is halved.",
            2, 3, 5, 2, 4, new[] { "Healing", "Ritual" }, "Healing / Ritual", ShamanPlaystyle.VillageBuilder, new Color(0.9f, 0.8f, 0.2f));

        CreateShaman("Kamala", "Kamala", "Eastern Nepal, Taplejung", "Limbu / Kirat — Mundhum tradition",
            "The most challenging run. Lowest stealth, highly visible, aggressive. Direct, fierce, and honest.",
            "Storm born", "For 3 seconds after defeating a corrupted spirit, her next spell costs no spirit power.",
            4, 2, 3, 5, 2, new[] { "Storm" }, "Storm / Purification", ShamanPlaystyle.Combat, new Color(0.8f, 0.2f, 0.2f));

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Shamans generated successfully!");
    }

    private static void CreateShaman(string id, string name, string region, string tradition, string desc, string abilityName, string abilityDesc,
        int speed, int spells, int faith, int spirit, int stealth, string[] fragments, string affinity, ShamanPlaystyle playstyle, Color color)
    {
        string path = $"Assets/ScriptableObjects/Spirits/Shaman_{id}.asset";
        ShamanData data = AssetDatabase.LoadAssetAtPath<ShamanData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<ShamanData>();
            AssetDatabase.CreateAsset(data, path);
        }

        data.shamanId = id;
        data.displayName = name;
        data.region = region;
        data.tradition = tradition;
        data.description = desc;
        data.specialAbilityName = abilityName;
        data.specialAbilityDescription = abilityDesc;
        data.speed = speed;
        data.spells = spells;
        data.faith = faith;
        data.spirit = spirit;
        data.stealth = stealth;
        data.startingSpiritFragments = fragments;
        data.spiritAffinity = affinity;
        data.playstyle = playstyle;
        data.primaryColor = color;

        EditorUtility.SetDirty(data);
    }
}
