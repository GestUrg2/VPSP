using UnityEngine;

namespace VPSP.Prototype
{
    public class VPSPPrototypeHUD : MonoBehaviour
    {
        private VPSPVehicleController vehicle;

        private GUIStyle titleStyle;
        private GUIStyle speedStyle;
        private GUIStyle infoStyle;

        public void SetVehicle(VPSPVehicleController value)
        {
            vehicle = value;
        }

        private void InitializeStyles()
        {
            if (titleStyle != null)
                return;

            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 14;
            titleStyle.normal.textColor = Color.white;

            speedStyle = new GUIStyle(GUI.skin.label);
            speedStyle.fontSize = 32;
            speedStyle.fontStyle = FontStyle.Bold;
            speedStyle.normal.textColor = Color.white;

            infoStyle = new GUIStyle(GUI.skin.label);
            infoStyle.fontSize = 13;
            infoStyle.normal.textColor = Color.white;
        }

        private void OnGUI()
        {
            InitializeStyles();

            GUI.color = new Color(.025f, .055f, .085f, .9f);

            GUI.Box(
                new Rect(18, 18, 275, 150),
                GUIContent.none
            );

            GUI.color = Color.white;

            GUI.Label(
                new Rect(32, 27, 245, 25),
                "VPSP  |  PROTOTYPE",
                titleStyle
            );

            GUI.Label(
                new Rect(32, 52, 245, 45),
                vehicle != null
                    ? vehicle.SpeedKmh.ToString("0") + " km/h"
                    : "-- km/h",
                speedStyle
            );

            GUI.Label(
                new Rect(32, 105, 245, 22),
                "Gyrophares : " +
                (vehicle != null && vehicle.BeaconsOn
                    ? "ACTIFS" : "OFF"),
                infoStyle
            );

            GUI.Label(
                new Rect(32, 130, 245, 22),
                "Deux-tons : " +
                (vehicle != null && vehicle.TwoToneOn
                    ? "ACTIF" : "OFF"),
                infoStyle
            );

            GUI.color = new Color(.02f, .04f, .06f, .8f);

            GUI.Box(
                new Rect(18, Screen.height - 65, 510, 48),
                GUIContent.none
            );

            GUI.color = Color.white;

            GUI.Label(
                new Rect(32, Screen.height - 55, 480, 28),
                "ZQSD : conduire   ESPACE : frein   C : caméra   R : reset",
                infoStyle
            );
        }
    }
}