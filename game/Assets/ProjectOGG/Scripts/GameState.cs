using System;
using UnityEngine;

[Serializable]
public sealed class GameState
{
    public enum Place { Church, Street, Bar }
    public enum Route { Undecided, CounterBlackmail, Dead }
    public enum Approach { None, Means, Opportunity }
    public enum AbsenceStage { NoNotice, Explainable, Commented, Felt }

    public const int AvailableBlocks = 8;
    const int SaveVersion = 2;
    const string SaveKey = "ogg.m1.v2";

    [SerializeField] int version = SaveVersion;
    [SerializeField] bool heardDemand;
    [SerializeField] Place place;
    [SerializeField] int blocksSpent;
    [SerializeField] int barVisits;
    [SerializeField] bool overheard, knowsName, knowsDebt, knowsWatch, knowsSignature, barSuspects;
    [SerializeField] bool streetThoughtShown, streetFromBar, watchLead, loanLead, barAttention;
    [SerializeField] Approach approach;
    [SerializeField] Route route;
    [SerializeField] AbsenceStage frankAbsence, nellAbsence;
    [SerializeField] bool consequenceSeen;

    public bool HeardDemand => heardDemand;
    public bool Outdoors => place == Place.Street;
    public bool StreetFromBar => streetFromBar;
    public Place Location => place;
    public int BlocksRemaining => AvailableBlocks - blocksSpent;
    public int BarVisits => barVisits;
    public Route FrankRoute => route;
    public AbsenceStage FrankAbsence => frankAbsence;
    public AbsenceStage NellAbsence => nellAbsence;
    public bool BarSuspects => barSuspects;
    public bool BarAttention => barAttention;
    public bool WatchLead => watchLead;
    public bool LoanLead => loanLead;
    public Approach FrankApproach => approach;
    public bool CanInvestigate => watchLead && loanLead && !HasEvidence
        && route == Route.Undecided && BlocksRemaining > 0;
    public bool ConsequenceSeen => consequenceSeen;
    public bool CanOverhear => !overheard && route == Route.Undecided && (barVisits == 1 || barVisits == 3);
    public bool HasEvidence => knowsName && knowsDebt && knowsWatch && knowsSignature;

    public void HearDemand() => heardDemand = true;
    public void ChangeLocation() => GoTo(Outdoors ? Place.Church : Place.Street);

    public void GoTo(Place destination)
    {
        if (destination == Place.Street) streetFromBar = place == Place.Bar;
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

    public bool MarkChurchExit()
    {
        if (streetThoughtShown) return false;
        streetThoughtShown = true;
        return true;
    }

    public bool FindWatchLead()
    {
        if (watchLead || route != Route.Undecided) return false;
        watchLead = true;
        return true;
    }

    public bool FindLoanLead()
    {
        if (loanLead || route != Route.Undecided) return false;
        loanLead = true;
        return true;
    }

    public bool Investigate()
    {
        if (!CanInvestigate || !TrySpendBlock()) return false;
        knowsName = knowsDebt = knowsWatch = knowsSignature = true;
        barAttention = true;
        return true;
    }

    public bool AdvanceApproach()
    {
        if (!HasEvidence || route != Route.Undecided || BlocksRemaining == 0) return false;
        if (approach == Approach.Opportunity) return false;
        approach = approach == Approach.None ? Approach.Means : Approach.Opportunity;
        return true;
    }

    public void CancelApproach() => approach = Approach.None;

    public void AskAround() => barSuspects = true;

    public bool Choose(Route choice)
    {
        if (!HasEvidence || route != Route.Undecided || choice == Route.Undecided
            || (choice == Route.Dead && approach != Approach.Opportunity) || !TrySpendBlock())
            return false;
        route = choice;
        approach = Approach.None;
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
                && Enum.IsDefined(typeof(Route), state.route)
                && Enum.IsDefined(typeof(Approach), state.approach) && state.BlocksRemaining >= 0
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
