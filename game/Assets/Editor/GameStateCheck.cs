using System;
using UnityEngine;

internal static class GameStateCheck
{
    internal static void Run()
    {
        var state = new GameState();
        if (state.BlocksRemaining != GameState.AvailableBlocks || state.HeardDemand || state.Outdoors)
            throw new InvalidOperationException("Game state has incorrect defaults.");
        state.HearDemand();
        state.ChangeLocation();
        for (int i = 0; i < GameState.AvailableBlocks; i++)
            if (!state.TrySpendBlock() || state.BlocksRemaining != GameState.AvailableBlocks - i - 1)
                throw new InvalidOperationException("Expected exactly one block to be spent.");
        state = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
        if (!state.HeardDemand || !state.Outdoors || state.BlocksRemaining != 0 || state.TrySpendBlock())
            throw new InvalidOperationException("Game state failed the JSON round trip or overspent.");
        state.ChangeLocation();
        if (!state.HeardDemand || state.Outdoors || state.BlocksRemaining != 0)
            throw new InvalidOperationException("Changing location lost game state.");
        Debug.Log("OGG state check PASS: default 8, exact spend, JSON round trip, ninth blocked, flag retained.");
    }
}
