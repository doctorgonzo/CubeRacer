using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bank : NetworkBehaviour
{
    public static Bank Instance { get; private set; }
    private float PlayerOneBet;
    private float PlayerTwoBet;
    private float PlayerThreeBet;
    private float PlayerFourBet;
    private float PlayerFiveBet;
    private int CubeOneOdds;
    private int CubeTwoOdds;
    private int CubeThreeOdds;
    private int CubeFourOdds;
    private int CubeFiveOdds;
    private Player Winner;
    private Player Loser;

    private void Awake()
    {
        Instance = this;
    }
}
