using UnityEngine;
using TMPro;
using Core.Patterns;

namespace Commodore
{
    /// <summary>
    /// Singleton that manages the game statistics display.
    /// Provides three display areas: left, center, and right.
    /// </summary>
    public class GameStats : Singleton<GameStats>
    {
        [Header("Display References")]
        [field: SerializeField] public TMP_Text LeftStatText { get; private set; }
        [field: SerializeField] public TMP_Text CenterStatText { get; private set; }
        [field: SerializeField] public TMP_Text RightStatText { get; private set; }

        [Header("Default Values")]
        [field: SerializeField] public string DefaultLeftStat { get; private set; } = "";
        [field: SerializeField] public string DefaultCenterStat { get; private set; } = "";
        [field: SerializeField] public string DefaultRightStat { get; private set; } = "";

        protected override void Awake()
        {
            base.Awake();

            // Initialize with default values
            SetLeftStat(DefaultLeftStat);
            SetCenterStat(DefaultCenterStat);
            SetRightStat(DefaultRightStat);
        }

        /// <summary>
        /// Sets the text for the left stat display.
        /// </summary>
        public void SetLeftStat(string text)
        {
            if (LeftStatText != null)
            {
                LeftStatText.text = text;
            }
        }

        /// <summary>
        /// Sets the text for the center stat display.
        /// </summary>
        public void SetCenterStat(string text)
        {
            if (CenterStatText != null)
            {
                CenterStatText.text = text;
            }
        }

        /// <summary>
        /// Sets the text for the right stat display.
        /// </summary>
        public void SetRightStat(string text)
        {
            if (RightStatText != null)
            {
                RightStatText.text = text;
            }
        }

        /// <summary>
        /// Gets the current left stat text.
        /// </summary>
        public string GetLeftStat()
        {
            return LeftStatText != null ? LeftStatText.text : "";
        }

        /// <summary>
        /// Gets the current center stat text.
        /// </summary>
        public string GetCenterStat()
        {
            return CenterStatText != null ? CenterStatText.text : "";
        }

        /// <summary>
        /// Gets the current right stat text.
        /// </summary>
        public string GetRightStat()
        {
            return RightStatText != null ? RightStatText.text : "";
        }

        /// <summary>
        /// Clears all stat displays.
        /// </summary>
        public void ClearAllStats()
        {
            SetLeftStat("");
            SetCenterStat("");
            SetRightStat("");
        }
    }
}
