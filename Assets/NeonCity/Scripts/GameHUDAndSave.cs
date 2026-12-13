using UnityEngine;

namespace NeonCity
{
    public class GameHUDAndSave : MonoBehaviour
    {
        [SerializeField] Transform player;
        [SerializeField] ArcadeCarController car;
        int cash = 2500;
        string status = "Welcome to Neon City";

        void Start()
        {
            if (PlayerPrefs.HasKey("NeonCash")) cash = PlayerPrefs.GetInt("NeonCash", 2500);
            if (player != null && PlayerPrefs.HasKey("NeonPX"))
                player.position = new Vector3(PlayerPrefs.GetFloat("NeonPX"), 1.1f, PlayerPrefs.GetFloat("NeonPZ"));
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5)) Save();
        }

        public void Save()
        {
            if (player != null)
            {
                PlayerPrefs.SetFloat("NeonPX", player.position.x);
                PlayerPrefs.SetFloat("NeonPZ", player.position.z);
            }
            PlayerPrefs.SetInt("NeonCash", cash);
            PlayerPrefs.Save();
            status = "Game saved";
        }

        void OnGUI()
        {
            GUIStyle title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            GUIStyle info = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
            GUI.Label(new Rect(22, 18, 420, 34), "NEON CITY  |  $" + cash, title);
            string speed = VehicleInteraction.IsPlayerDriving && car != null ? "  |  " + Mathf.RoundToInt(car.SpeedKmh) + " KM/H" : "";
            GUI.Label(new Rect(22, 52, 500, 28), status + speed, info);
            GUI.Label(new Rect(22, Screen.height - 34, 500, 24), "WASD: Move/Drive   SPACE: Jump   F: Enter/Exit   F5: Save", info);
        }
    }
}