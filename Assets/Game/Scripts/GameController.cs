using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Intance;
    public int Points = 0;
    public TextMeshProUGUI txtPoints;
    public float TimeRemaining = 59;
    public TextMeshProUGUI txtTimeRemaining;
    public TextMeshProUGUI txtLevel;
    private void Awake()
    {
        Intance = this;
    }

    private void Start()
    {
        txtLevel.text = $"Level {LunaManager.ins.level}";
        UpdatePoint(0);
        TimeRemaining = LunaManager.ins.TimeCreative;
    }

    private void Update()
    {
        if (TimeRemaining<0)
        {
            txtTimeRemaining.text = $"00:{00}";
            return;
        }
        TimeRemaining -= Time.deltaTime;
        txtTimeRemaining.text = $"00:{(int)TimeRemaining}";
    }

    public void UpdatePoint(int value)
    {
        Points += value;
        txtPoints.text = Points.ToString();
    }
}
