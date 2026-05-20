using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SpellForgeManager : MonoBehaviour
{
    [Header("Recipes")]
    [SerializeField] private SpellRecipe[] recipes;

    [Header("Fragment combinations for procedural discovery")]
    [SerializeField] private FragmentCombinationRule[] combinationRules;

    private List<string> knownFragments => GameManager.Instance.State.knownSpiritFragments;
    private List<string> knownSpells => GameManager.Instance.State.discoveredSpells;

    public event UnityAction<ForgeResult> OnForgeAttempt;

    public List<string> GetKnownFragments() => new List<string>(knownFragments);
    public List<SpellData> GetKnownSpells()
    {
        var result = new List<SpellData>();
        foreach (var id in knownSpells)
        {
            var spell = Resources.Load<SpellData>($"Spells/{id}");
            if (spell != null) result.Add(spell);
        }
        return result;
    }

    public ForgeResult TryForge(string[] fragments, string[] spells = null)
    {
        if (recipes == null) recipes = new SpellRecipe[0];
        if (spells == null) spells = new string[0];

        float cost = CalculateCost(fragments, spells);
        if (GameManager.Instance.State.spiritPower < cost)
            return ForgeResult.InsufficientPower(cost);

        GameManager.Instance.ModifySpiritPower(-cost);

        foreach (var recipe in recipes)
        {
            if (recipe.Matches(fragments, spells))
                return AttemptRecipe(recipe, cost);
        }

        return AttemptProcedural(fragments, spells, cost);
    }

    ForgeResult AttemptRecipe(SpellRecipe recipe, float totalCost)
    {
        float roll = Random.value;

        if (roll >= 0.7f)
        {
            GameManager.Instance.AddSpell(recipe.resultSpell.spellId);
            return ForgeResult.FullSuccess(recipe.resultSpell);
        }
        else if (roll >= 0.3f && recipe.partialResult != null)
        {
            GameManager.Instance.AddSpell(recipe.partialResult.spellId);
            return ForgeResult.PartialSuccess(recipe.partialResult);
        }
        else
        {
            float returned = recipe.spiritCost * recipe.spiritReturnOnFail;
            string hint = recipe.hintFragment;

            var shaman = GameManager.Instance.GetSelectedShaman();
            if (shaman != null && shaman.playstyle == ShamanPlaystyle.SpellMastery)
            {
                returned = totalCost * 0.5f;
                if (string.IsNullOrEmpty(hint))
                {
                    if (recipe.requiredFragments != null && recipe.requiredFragments.Length > 0)
                    {
                        hint = recipe.requiredFragments[0];
                    }
                }
            }

            GameManager.Instance.ModifySpiritPower(returned);

            if (!string.IsNullOrEmpty(hint))
                GameManager.Instance.AddSpiritFragment(hint);

            return ForgeResult.Failure(returned, hint);
        }
    }

    ForgeResult AttemptProcedural(string[] fragments, string[] spells, float totalCost)
    {
        if (combinationRules == null || combinationRules.Length == 0)
        {
            HandleForgeFailureNoRecipe(totalCost);
            return ForgeResult.NoRecipeMatch();
        }

        foreach (var rule in combinationRules)
        {
            if (rule.Matches(fragments))
            {
                float roll = Random.value;
                if (roll >= 0.5f)
                {
                    var spell = Resources.Load<SpellData>($"Spells/{rule.outputSpellId}");
                    if (spell != null)
                    {
                        GameManager.Instance.AddSpell(spell.spellId);
                        return ForgeResult.FullSuccess(spell);
                    }
                }
                HandleForgeFailureNoRecipe(totalCost);
                return ForgeResult.NoRecipeMatch();
            }
        }

        HandleForgeFailureNoRecipe(totalCost);
        return ForgeResult.NoRecipeMatch();
    }

    void HandleForgeFailureNoRecipe(float totalCost)
    {
        float returned = 0f;
        var shaman = GameManager.Instance.GetSelectedShaman();
        if (shaman != null && shaman.playstyle == ShamanPlaystyle.SpellMastery)
        {
            returned = totalCost * 0.5f;
            GameManager.Instance.ModifySpiritPower(returned);
        }
    }

    float CalculateCost(string[] fragments, string[] spells)
    {
        float baseCost = GameManager.Config.forgeBaseCost;
        baseCost += fragments.Length * 5f;
        baseCost += (spells?.Length ?? 0) * 10f;
        return baseCost;
    }

    public FragmentCombinationRule FindMatchingRule(string[] fragments)
    {
        if (combinationRules == null) return null;
        foreach (var rule in combinationRules)
            if (rule.Matches(fragments)) return rule;
        return null;
    }
}

[System.Serializable]
public class FragmentCombinationRule
{
    public string ruleId;
    public string[] inputFragments;
    public string outputSpellId;
    public float successChance = 0.5f;

    public bool Matches(string[] fragments)
    {
        if (inputFragments == null || inputFragments.Length == 0) return false;
        if (fragments == null || fragments.Length < inputFragments.Length) return false;

        foreach (var req in inputFragments)
        {
            bool found = false;
            foreach (var f in fragments)
                if (f == req) { found = true; break; }
            if (!found) return false;
        }
        return true;
    }
}

public struct ForgeResult
{
    public ForgeOutcome outcome;
    public SpellData spell;
    public float spiritReturned;
    public string hintFragment;
    public float cost;

    public static ForgeResult FullSuccess(SpellData spell) =>
        new ForgeResult { outcome = ForgeOutcome.FullSuccess, spell = spell };

    public static ForgeResult PartialSuccess(SpellData spell) =>
        new ForgeResult { outcome = ForgeOutcome.PartialSuccess, spell = spell };

    public static ForgeResult Failure(float spiritReturned, string hintFragment) =>
        new ForgeResult { outcome = ForgeOutcome.Failure, spiritReturned = spiritReturned, hintFragment = hintFragment };

    public static ForgeResult InsufficientPower(float required) =>
        new ForgeResult { outcome = ForgeOutcome.InsufficientPower, cost = required };

    public static ForgeResult NoRecipeMatch() =>
        new ForgeResult { outcome = ForgeOutcome.NoRecipeMatch };
}

public enum ForgeOutcome
{
    FullSuccess,
    PartialSuccess,
    Failure,
    InsufficientPower,
    NoRecipeMatch
}