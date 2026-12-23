using System;
using UnityEngine;

internal static class GameStateCheck
{
    internal static void Run()
    {
        CheckRoute(GameState.Route.CounterBlackmail, true);
        CheckRoute(GameState.Route.Dead, false);
        var state = new GameState();
        for (int i = 0; i < 8; i++)
            Require(state.TrySpendBlock(), "expected eight blocks");
        Require(!state.TrySpendBlock(), "ninth block must fail");
        Debug.Log("OGG M1 state PASS: free listen, separate leads, confirmation cost, staged exclusive routes, JSON, no overspend.");
    }

    static void CheckRoute(GameState.Route route, bool listen)
    {
        var state = new GameState();
        Require(state.BlocksRemaining == 8 && !state.HeardDemand && !state.HasEvidence, "defaults");
        Require(!state.Choose(route), "route available before evidence");
        state.HearDemand();
        state.GoTo(GameState.Place.Bar);
        if (listen) Require(state.Overhear(), "first window");
        else
        {
            state.GoTo(GameState.Place.Street);
            state.GoTo(GameState.Place.Bar);
            Require(!state.CanOverhear, "missed optional window");
        }
        Require(state.BlocksRemaining == 8 && !state.HasEvidence, "listen altered cost or evidence");
        Require(state.FindWatchLead() && !state.Investigate(), "watch alone unlocked confirmation");
        state = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
        Require(state.WatchLead && !state.LoanLead && state.BlocksRemaining == 8, "first lead lost");
        Require(state.FindLoanLead() && state.BlocksRemaining == 8, "separate free loan lead");
        Require(state.Investigate() && state.BlocksRemaining == 7 && state.HasEvidence && state.BarAttention,
            "investigation");
        Require(!state.Investigate(), "paid twice for evidence");
        state.AskAround();
        state = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
        Require(state.HeardDemand && state.HasEvidence && state.BarSuspects && state.BlocksRemaining == 7, "state round trip");
        if (route == GameState.Route.Dead)
        {
            Require(!state.Choose(route), "death available without approach");
            Require(state.AdvanceApproach() && !state.Choose(route), "missing opportunity");
            Require(state.AdvanceApproach() && state.BlocksRemaining == 7, "approach spent time");
            state = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
            Require(state.FrankApproach == GameState.Approach.Opportunity, "approach lost on reload");
        }
        Require(state.Choose(route) && state.BlocksRemaining == 6, "route commit");
        Require(!state.Choose(GameState.Route.Dead), "duplicate route");
        if (route == GameState.Route.Dead)
            Require(state.FrankAbsence == GameState.AbsenceStage.Explainable, "premature absence");
        state.GoTo(GameState.Place.Street);
        state = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
        Require(state.Outdoors && state.StreetFromBar, "street entrance lost on reload");
        state.GoTo(GameState.Place.Bar);
        state.SeeConsequence();
        state = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
        Require(state.ConsequenceSeen && state.FrankRoute == route && state.BlocksRemaining == 6, "consequence round trip");
    }

    static void Require(bool pass, string name)
    {
        if (!pass) throw new InvalidOperationException("M1 state check: " + name);
    }
}
