using UnityEngine;

[CreateAssetMenu(fileName = "SpellRecipe", menuName = "Banjhakri/Spell Recipe")]
public class SpellRecipe : ScriptableObject
{
    public string recipeId;

    [Header("Required fragments")]
    public string[] requiredFragments;

    [Header("Required spells (for multi-tier)")]
    public string[] requiredSpells;

    [Header("Output")]
    public SpellData resultSpell;
    public SpellData partialResult;

    [Header("Costs")]
    public float spiritCost = 15f;
    public float partialCostMultiplier = 0.5f;

    [Header("Failure rewards")]
    public string hintFragment;
    public float spiritReturnOnFail = 0.2f;

    public bool Matches(string[] fragments, string[] spells)
    {
        if (!ContainsAll(requiredFragments, fragments)) return false;
        if (requiredSpells != null && requiredSpells.Length > 0)
            if (!ContainsAll(requiredSpells, spells)) return false;
        return true;
    }

    static bool ContainsAll(string[] need, string[] have)
    {
        foreach (var n in need)
        {
            bool found = false;
            foreach (var h in have)
                if (h == n) { found = true; break; }
            if (!found) return false;
        }
        return true;
    }
}