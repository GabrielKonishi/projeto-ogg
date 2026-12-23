using System;
using UnityEngine;

[Serializable]
public sealed class GameState
{
    public enum Place { Church, Street, Bar }
    public enum Route { Undecided, CounterBlackmail, Dead }
    public enum AbsenceStage { NoNotice, Explainable, Commented, Felt }

    public const int AvailableBlocks = 8;
    const int SaveVersion = 1;
    const string SaveKey = "ogg.m1";

    [SerializeField] int version = SaveVersion;
    [SerializeField] bool heardDemand;
    [SerializeField] Place place;
    [SerializeField] int blocksSpent;
    [SerializeField] int barVisits;
    [SerializeField] bool overheard, knowsName, knowsDebt, knowsWatch, knowsSignature, barSuspects;
    [SerializeField] Route route;
    [SerializeField] AbsenceStage frankAbsence, nellAbsence;
    [SerializeField] bool consequenceSeen;

    public bool HeardDemand => heardDemand;
    public bool Outdoors => place == Place.Street;
    public Place Location => place;
    public int BlocksRemaining => AvailableBlocks - blocksSpent;
    public int BarVisits => barVisits;
    public Route FrankRoute => route;
    public AbsenceStage FrankAbsence => frankAbsence;
    public AbsenceStage NellAbsence => nellAbsence;
    public bool BarSuspects => barSuspects;
    public bool ConsequenceSeen => consequenceSeen;
    public bool CanOverhear => !overheard && route == Route.Undecided && (barVisits == 1 || barVisits == 3);
    public bool HasEvidence => knowsName && knowsDebt && knowsWatch && knowsSignature;

    public void HearDemand() => heardDemand = true;
    public void ChangeLocation() => GoTo(Outdoors ? Place.Church : Place.Street);

    public void GoTo(Place destination)
    {
        place = destination;
        if (place == Place.Bar) barVisits++;
    }

    public bool TrySpendBlock()
    {
        if (BlocksRemaining <= 0) return false;
        blocksSpent++;
        UpdateAbsences();
        return true;
    }

    void UpdateAbsences()
    {
        nellAbsence = blocksSpent >= 6 ? AbsenceStage.Felt
            : blocksSpent >= 3 ? AbsenceStage.Commented : AbsenceStage.NoNotice;
        if (route == Route.Dead)
            frankAbsence = blocksSpent >= 3 ? AbsenceStage.Commented : AbsenceStage.Explainable;
    }

    public bool Overhear()
    {
        if (!CanOverhear) return false;
        overheard = true;
        return true;
    }

    public bool Investigate()
    {
        if (HasEvidence || route != Route.Undecided || !TrySpendBlock()) return false;
        knowsName = knowsDebt = knowsWatch = knowsSignature = true;
        return true;
    }

    public void AskAround() => barSuspects = true;

    public bool Choose(Route choice)
    {
        if (!HasEvidence || route != Route.Undecided || choice == Route.Undecided || !TrySpendBlock())
            return false;
        route = choice;
        UpdateAbsences();
        return true;
    }

    public void SeeConsequence()
    {
        consequenceSeen = true;
        if (route == Route.Dead) frankAbsence = AbsenceStage.Commented;
    }

    public void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    public static GameState Load()
    {
        try
        {
            var state = JsonUtility.FromJson<GameState>(PlayerPrefs.GetString(SaveKey, ""));
            if (state != null && state.version == SaveVersion && Enum.IsDefined(typeof(Place), state.place)
                && Enum.IsDefined(typeof(Route), state.route) && state.BlocksRemaining >= 0
                && state.BlocksRemaining <= AvailableBlocks)
                return state;
        }
        catch (ArgumentException)
        {
            // A corrupt snapshot starts a fresh slice.
        }
        return new GameState();
    }

    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
