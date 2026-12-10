using System;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEngine;
using TMPro;
using System.Linq;

public class GameSaveScript : MonoBehaviour
{
    public static GameSaveScript First;

    [SerializeField] TMP_Text scoreBoardText;





    [Serializable]
    public class saveData
    {
        public long saveCounter;
        public string saveID;

        public int highscore;

        public float playtimeSeconds;


        public int[] TopScores;

        public saveData()
        {
            this.saveCounter = 0;
            this.saveID = null;
            this.highscore = 0;
            this.playtimeSeconds = 0;
            this.TopScores = new int[] { };

        }
    }
    public saveData currentData;

    string json;
    public string filePath;

    public void SaveGame(saveData data)
    {
        string jsonString = JsonUtility.ToJson(data);
        data.saveCounter++;
        File.WriteAllText(filePath, jsonString );
    }
    public saveData LoadGame()
    {
        if (File.Exists(filePath)) 
        {
            string jsonString = File.ReadAllText(filePath);
            saveData data = JsonUtility.FromJson<saveData>(jsonString);


            foreach (var TopScore in data.TopScores) 
            {
                scoreBoardText.text = scoreBoardText.text + "\n" + TopScore ;
            }


                return data;
        }
        return new saveData();
    }
    void Awake()
    {
        
        filePath = UnityEngine.Application.persistentDataPath + "/playerdata.json";
        First = this;
        DontDestroyOnLoad(this.gameObject);
        currentData = LoadGame();
        Debug.Log(currentData);
    }
    void Paused()
    {
       SaveGame(currentData);
    }
    private void OnApplicationFocus(bool focus)
    {
        SaveGame(currentData);
    }
    private void OnApplicationPause(bool pause)
    {
        SaveGame(currentData);
    }
    public void ClearSave()
    {
        if (File.Exists(filePath))
            File.Delete(filePath);
        currentData = new saveData();
    }


    public void UpdateTopScores(int Score)
    {
        if (Score != 0)
        {
            Array.Resize(ref currentData.TopScores, currentData.TopScores.Length + 1);
            currentData.TopScores[currentData.TopScores.Length - 1] = Score;
        }

        scoreBoardText = GameObject.Find("Canvas/ScrollContainer/ViewRect/Content/Scores").GetComponent<TMP_Text>();

        if(scoreBoardText != null)
        {
            Array.Sort(currentData.TopScores);
            Array.Reverse(currentData.TopScores);

            if (currentData.TopScores.Length > 9)
            {
                currentData.TopScores = currentData.TopScores.Take(9).ToArray();
            }

            scoreBoardText.text = "";
            scoreBoardText.text = currentData.highscore.ToString();
            for (int i = 1; i < currentData.TopScores.Length; i++)
            {
                if (currentData.TopScores[i] != 0)
                {
                    scoreBoardText.text = scoreBoardText.text + "\n" + currentData.TopScores[i];
                }

            }
        }

        SaveGame(currentData);
    }
}
