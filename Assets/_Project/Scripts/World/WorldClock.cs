using System;
using UnityEngine;

namespace EgyptBetweenWorlds.World
{
    /// <summary>Simple accelerated 24-hour clock and directional sun cycle.</summary>
    public sealed class WorldClock : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField, Range(0f, 24f)] private float startingHour = 8f;
        [SerializeField, Min(1f)] private float realSecondsPerGameMinute = 2f;
        [SerializeField] private bool advanceTime = true;

        public int Day { get; private set; } = 1;
        public float Hour { get; private set; }
        public event Action<int, float> TimeChanged;

        public string TimeText
        {
            get
            {
                int hours = Mathf.FloorToInt(Hour);
                int minutes = Mathf.FloorToInt((Hour - hours) * 60f);
                return $"{hours:00}:{minutes:00}";
            }
        }

        private void Awake()
        {
            Hour = startingHour;
            UpdateSun();
        }

        private void Update()
        {
            if (!advanceTime)
                return;

            Hour += Time.deltaTime / (realSecondsPerGameMinute * 60f);
            if (Hour >= 24f)
            {
                Hour -= 24f;
                Day++;
            }

            UpdateSun();
            TimeChanged?.Invoke(Day, Hour);
        }

        private void UpdateSun()
        {
            if (sun == null)
                return;

            float sunAngle = (Hour / 24f) * 360f - 90f;
            sun.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

            float daylight = Mathf.Clamp01(Mathf.Sin((Hour - 6f) / 12f * Mathf.PI));
            sun.intensity = Mathf.Lerp(0.05f, 1.1f, daylight);
        }

        public void SetTime(int day, float hour)
        {
            Day = Mathf.Max(1, day);
            Hour = Mathf.Repeat(hour, 24f);
            UpdateSun();
            TimeChanged?.Invoke(Day, Hour);
        }
    }
}
