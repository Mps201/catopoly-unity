using System;
using UnityEngine;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class CatData
    {
        public int Id { get; }
        public string Name { get; }
        public CatState State { get; private set; }
        public Vector3 Position { get; set; }
        public Vector3 TargetPosition { get; set; }
        public CatStats Stats { get; set; } = new CatStats();

        public float Satiety { get; private set; }
        public float Mood { get; private set; }
        public float WoolTimer { get; private set; }

        public event Action<float> OnSatietyChanged;
        public event Action<float> OnMoodChanged;
        public event Action<float> OnWoolTimerChanged;
        public event Action OnWoolReady;
        public event Action<CatState> OnStateChanged;

        public CatData(int id, string name, Vector3 startPosition)
        {
            Id = id;
            Name = name;
            Position = startPosition;
            TargetPosition = startPosition;
            State = CatState.Idle;
            Satiety = 100f;
            Mood = 100f;
            WoolTimer = 0f;
        }

        public void SetSatiety(float value)
        {
            Satiety = Mathf.Clamp(value, 0f, 100f);
            OnSatietyChanged?.Invoke(Satiety);
        }

        public void SetMood(float value)
        {
            Mood = Mathf.Clamp(value, 0f, 100f);
            OnMoodChanged?.Invoke(Mood);
        }

        public void SetWoolTimer(float value)
        {
            WoolTimer = Mathf.Max(0f, value);
            OnWoolTimerChanged?.Invoke(WoolTimer);
        }

        public void SetState(CatState state)
        {
            State = state;
            OnStateChanged?.Invoke(state);
        }

        public void ConsumeWool()
        {
            WoolTimer = 0f;
            OnWoolTimerChanged?.Invoke(WoolTimer);
            OnWoolReady?.Invoke();
        }
    }
}