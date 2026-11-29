using UnityEngine;
using EgyptBetweenWorlds.Interaction;
using EgyptBetweenWorlds.Vehicles;
using EgyptBetweenWorlds.World;

namespace EgyptBetweenWorlds.UI
{
    /// <summary>
    /// Temporary built-in HUD for the first systems test.
    /// Replace with authored UI Toolkit or Canvas UI before a public release.
    /// </summary>
    public sealed class PrototypeWorldHUD : MonoBehaviour
    {
        [SerializeField] private WorldClock worldClock;
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private ArcadeVehicleController vehicleController;

        private GUIStyle labelStyle;
        private GUIStyle promptStyle;

        private void OnGUI()
        {
            EnsureStyles();

            if (worldClock != null)
                GUI.Label(new Rect(20f, 20f, 280f, 32f),
                    $"DAY {worldClock.Day}   {worldClock.TimeText}", labelStyle);

            if (vehicleController != null && vehicleController.enabled)
                GUI.Label(new Rect(20f, 58f, 280f, 32f),
                    $"{Mathf.RoundToInt(vehicleController.SpeedKph)} km/h", labelStyle);

            if (playerInteractor != null && !string.IsNullOrEmpty(playerInteractor.CurrentPrompt))
            {
                float width = 420f;
                GUI.Label(new Rect((Screen.width - width) * 0.5f, Screen.height * 0.72f,
                    width, 42f), playerInteractor.CurrentPrompt, promptStyle);
            }
        }

        private void EnsureStyles()
        {
            if (labelStyle != null) return;

            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            promptStyle = new GUIStyle(labelStyle)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 20
            };
        }
    }
}
