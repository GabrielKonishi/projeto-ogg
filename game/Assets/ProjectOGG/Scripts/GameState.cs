using System;
using UnityEngine;

[Serializable]
public sealed class GameState
{
    public const int AvailableBlocks = 8;

    [SerializeField] bool heardDemand;
    [SerializeField] bool outdoors;
    [SerializeField] int blocksSpent;

    public bool HeardDemand => heardDemand;
    public bool Outdoors => outdoors;
    public int BlocksRemaining => AvailableBlocks - blocksSpent;

    public void HearDemand() => heardDemand = true;
    public void ChangeLocation() => outdoors = !outdoors;

    public bool TrySpendBlock()
    {
        if (BlocksRemaining == 0) return false;
        blocksSpent++;
        return true;
    }
}
