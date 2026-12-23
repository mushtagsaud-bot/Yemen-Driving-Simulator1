using UnityEngine;
using YemenDrivingSimulator.Vehicle;

namespace YemenDrivingSimulator.Presentation
{
    public sealed class VehicleTelemetryHud : MonoBehaviour
    {
        [SerializeField] private WheelColliderVehicleController vehicle;
        [SerializeField] private VehicleDrivetrain drivetrain;

        private GUIStyle panelStyle;
        private GUIStyle textStyle;

        public void SetVehicle(WheelColliderVehicleController configuredVehicle)
        {
            vehicle = configuredVehicle;
            drivetrain = configuredVehicle == null ? null : configuredVehicle.Drivetrain;
        }

        private void OnGUI()
        {
            if (vehicle == null || drivetrain == null)
            {
                return;
            }

            EnsureStyles();
            const int panelWidth = 300;
            const int panelHeight = 160;
            Rect panel = new Rect(16f, 16f, panelWidth, panelHeight);
            GUI.Box(panel, GUIContent.none, panelStyle);

            string telemetry = $"SPEED   {vehicle.SpeedKph:000} km/h\n"
                               + $"ENGINE  {drivetrain.EngineRpm:0000} RPM\n"
                               + $"GEAR    {drivetrain.GearLabel}\n"
                               + $"MODE    {drivetrain.Mode}";
            GUI.Label(new Rect(panel.x + 14f, panel.y + 10f, panel.width - 24f, 86f), telemetry, textStyle);
            GUI.Label(
                new Rect(panel.x + 14f, panel.y + 94f, panel.width - 24f, 58f),
                "W/S throttle/brake  A/D steer  Space handbrake\nLeft Shift clutch  M mode  E/Q shift  R/N/F gears",
                textStyle);
        }

        private void EnsureStyles()
        {
            if (textStyle != null)
            {
                return;
            }

            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = MakePanelTexture();
            textStyle = new GUIStyle(GUI.skin.label);
            textStyle.fontSize = 14;
            textStyle.fontStyle = FontStyle.Bold;
            textStyle.normal.textColor = Color.white;
        }

        private static Texture2D MakePanelTexture()
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, new Color(0.04f, 0.06f, 0.08f, 0.82f));
            texture.Apply();
            return texture;
        }
    }
}
