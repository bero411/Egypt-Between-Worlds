using UnityEngine;
using EgyptBetweenWorlds.Interaction;
using EgyptBetweenWorlds.Vehicles;
using EgyptBetweenWorlds.World;
using EgyptBetweenWorlds.Economy;

namespace EgyptBetweenWorlds.UI
{
    /// <summary>Temporary built-in HUD for early systems testing.</summary>
    public sealed class PrototypeWorldHUD : MonoBehaviour
    {
        [SerializeField] private WorldClock worldClock;
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private ArcadeVehicleController vehicleController;
        [SerializeField] private PlayerWallet playerWallet;

        private GUIStyle labelStyle;
        private GUIStyle promptStyle;

        private void OnGUI()
        {
            EnsureStyles();
            if (worldClock != null)
                GUI.Label(new Rect(20f, 20f, 280f, 32f),
                    "DAY " + worldClock.Day + "   " + worldClock.TimeText, labelStyle);
            if (playerWallet != null)
                GUI.Label(new Rect(20f, 54f, 280f, 32f),
                    "CASH  $" + playerWallet.Balance.ToString("N0"), labelStyle);
            if (vehicleController != null && vehicleController.enabled)
                GUI.Label(new Rect(20f, 88f, 280f, 32f),
                    Mathf.RoundToInt(vehicleController.SpeedKph) + " km/h", labelStyle);
            if (playerInteractor != null && !string.IsNullOrEmpty(playerInteractor.CurrentPrompt))
            {
                float width = 520f;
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
