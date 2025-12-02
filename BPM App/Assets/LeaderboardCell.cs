using System;
using TMPro;
using UnityEngine;

public class LeaderboardCell : MonoBehaviour
{
    public TMP_Text cellRank;
    public TMP_Text cellName;
    public TMP_Text cellScore;

    public void PopulateCell(string time, string bpm)
    {
        cellName.text = time;
        cellScore.text = bpm;
    }

    public void PopulateCell(int rank, string name, string score)
    {
        cellRank.text = rank.ToString();
        PopulateCell(name, score);
    }
}
