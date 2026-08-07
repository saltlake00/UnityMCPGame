using System;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public int Level { get; private set; } = 1;
    public float CurrentExp { get; private set; } = 0f;
    public float ExpToNextLevel { get; private set; } = 10f;

    public event Action<int> OnLevelUp;

    public void AddExp(float amount)
    {
        CurrentExp += amount;

        while (CurrentExp >= ExpToNextLevel)
        {
            CurrentExp -= ExpToNextLevel;
            Level++;
            ExpToNextLevel = 10f + Level * 5f;
            OnLevelUp?.Invoke(Level);
        }
    }
}
