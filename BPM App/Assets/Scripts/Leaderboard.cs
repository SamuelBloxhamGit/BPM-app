using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[Serializable]
public class Leaderboard : MonoBehaviour
{

    public GameObject infoScreen;

    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

    public LeaderboardCell[] cells;

    public bool generateRanks = false;


    private void Awake()
    {
        LoadFromFile();
        SortLeaderboard();
        PopulateCells();

    }


    void PopulateCells()
    {
        if (generateRanks)
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (i < entries.Count)
                {
                    cells[i].PopulateCell(i + 1, entries[i].time, entries[i].bpm);
                    cells[i].gameObject.SetActive(true);
                }
                else
                {
                    cells[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (i < entries.Count)
                {

                    print("ADDED NEW ENTRY" + i);
                    cells[i].PopulateCell(entries[i].time, entries[i].bpm);
                    cells[i].gameObject.SetActive(true);
                }
                else
                {

                    print("disable" + i);
                    cells[i].gameObject.SetActive(false);
                }
            }
        }


    }

    // Add a new score
    public void AddEntry(string time, string bpm)
    {
        entries.Add(new LeaderboardEntry(time, bpm));


        SortLeaderboard();
        PopulateCells();
        SaveToFile();
    }



    // Sort entries from highest to lowest score
    private void SortLeaderboard()
    {
        entries = entries.OrderByDescending(e => DateTime.Parse(e.time)).ToList();
    }


    private const int LeaderboardLimit = 10;





    //SAVING TO LOCAL STORAGE=================================================================================================

    public static string FileName => Application.persistentDataPath + "/history.json";

    public void LoadFromFile()
    {
        if (File.Exists(FileName))
        {
            string json = File.ReadAllText(FileName);
            entries = JsonUtility.FromJson<LeaderboardListWrapper>(json)?.wrapperEntries ?? new List<LeaderboardEntry>();
        }
        else
        {
            entries = new List<LeaderboardEntry>();
        }
    }

    public void SaveToFile()
    {
        string json = JsonUtility.ToJson(new LeaderboardListWrapper { wrapperEntries = entries }, true);
        File.WriteAllText(FileName, json);
    }


    [ContextMenu("Clear Save")]
    public void ClearSaveFile()
    {
        if (File.Exists(FileName))
        {
            File.Delete(FileName);
            Debug.Log("Leaderboard save file deleted.");
        }
        else
        {
            Debug.Log("No leaderboard file to delete.");
        }

        entries.Clear(); // Clear in-memory list too
    }



    [Serializable]
    private class LeaderboardListWrapper
    {
        public List<LeaderboardEntry> wrapperEntries;
    }




}

[Serializable]
public class LeaderboardEntry
{
    public string time;

    public string bpm;


    // Constructor to easily create new entries
    public LeaderboardEntry(string time, string bpm)
    {
        this.time = time;
        this.bpm = bpm;
    }
}
