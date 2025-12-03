using RDG;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    static int dataType = 0;


    float taps = 0;

    float totalTime = 15;

    float time = 0;

    bool isCounting = false;

    [SerializeField]
    Leaderboard leaderboard;

    [SerializeField]
    TMP_Text clockText;

    [SerializeField]
    TMP_Text countdownText;

    [SerializeField]
    TMP_Text dataTypeText;
    [SerializeField]
    TMP_Text BPMText;

    [SerializeField]
    TMP_Text tapsText;

    [SerializeField]
    TMP_Text tapButtonText;

    [SerializeField]
    Button tapButton;

    [SerializeField]
    Image[] timeTypeButtons;


    [SerializeField]
    Toggle vibrationToggle;


    [SerializeField]
    GameObject bottomBar;

    [SerializeField]
    GameObject resetButton;

    [SerializeField]
    CanvasGroup infoScreen;


    private void Start()
    {
        switch (PlayerPrefs.GetInt("vibration"))
        {
            case 0:
                vibrationToggle.isOn = true;
                break;
            case 1:
                vibrationToggle.isOn = false;
                break;
            default:
                break;
        }
    }

    public void ChangeDataType(int type)
    {
        dataType = type;


        string dataPrefix = "";

        if (dataType == 0)
        {
            dataPrefix = "Average BPM: ";
        }
        else if (dataType == 1)
        {
            dataPrefix = "Resp Rate: ";
        }

        dataTypeText.text = dataPrefix;
    }

    public void ToggleInfoScreen(bool screenEnable)
    {
        if(screenEnable)
        {
            infoScreen.alpha = 1;
            infoScreen.interactable = true;
            infoScreen.blocksRaycasts = true;
        }
        else
        {
            infoScreen.alpha = 0;
            infoScreen.interactable = false;
            infoScreen.blocksRaycasts = false;
        }
    }

    public void UpdateVibration()
    {
        if (vibrationToggle.isOn == true)
        {
            PlayerPrefs.SetInt("vibration", 0);
        }
        else
        {
            PlayerPrefs.SetInt("vibration", 1);
        }
    }


    public void ChangeTimeType(int newTimeType)
    {

        if (isCounting)
            return;

        foreach (Image image in timeTypeButtons)
        {
            image.enabled = false;
        }

        timeTypeButtons[newTimeType].enabled = true;

        switch (newTimeType)
        {
            case 0:
                totalTime = 15;
                break;
            case 1:
                totalTime = 30;
                break;
            case 2:
                totalTime = 60;
                break;

            default:
                break;
        }
    }


    public void TapButtonPressed()
    {
        if (isCounting == false)
        {
            isCounting = true;
            time = totalTime;
            tapButtonText.text = "Tap Here";
            AddTap(1);
            resetButton.SetActive(true);
            bottomBar.SetActive(false);
        }
        else
        {
            AddTap(1);
        }
    }

    private void CountdownEnded()
    {
        isCounting = false;

        tapButton.interactable = false;

        print(taps + " : " + totalTime);


        BPMText.text = string.Format("{0:#0.##}", ((taps / totalTime) * 60f));

        string dataPrefix = "";

        if(dataType == 0)
        {
            dataPrefix = "BPM";
        }
        else if(dataType == 1)
        {
            dataPrefix = "Resp Rate";
        }

        leaderboard.AddEntry(DateTime.Now.ToString(), string.Format("{1}: {0:#0.##}", ((taps / totalTime) * 60f), dataPrefix));

        countdownText.text = "Time: 0";
        taps = 0;

        tapButtonText.text = "";


    }

    public void ResetTapButton()
    {
        isCounting = false;

        resetButton.SetActive(false);

        bottomBar.SetActive(true);

        tapButtonText.text = "Tap To Start";

        tapButton.interactable = true;

        countdownText.text = "Time: 0";
        taps = 0;

    }


    public void AddTap(int increment)
    {
        taps += increment;
        tapsText.text = "Taps: " + taps.ToString();

        if (vibrationToggle.isOn)
        {
            Vibration.Vibrate(20, 100);
            //VibrateShort(20);
            //Handheld.Vibrate();
        }
    }

    int fakeTime = 0;

    // Update is called once per frame
    void Update()
    {


        //countdownText.text = fakeTime.ToString();

        //fakeTime++;

        string digital = DateTime.Now.ToString("HH:mm");

        clockText.text = digital;


        if (isCounting)
        {
            if (time > 0)
            {

                BPMText.text = string.Format("{0:#0.##}", (taps / (totalTime - time)) * 60f);

                countdownText.text = string.Format("Time: {0:#0.##}", time);

                time -= Time.deltaTime;

            }
            else
            {
                CountdownEnded();
            }
        }
    }


}
