using UnityEngine;
namespace NeonCity {
public class GameHUDAndSave:MonoBehaviour {
 public Transform player; public ArcadeCarController car; public static int Cash=2500; string message="Welcome to Neon City"; public static void AddCash(int amount){Cash+=amount;}
 void Start(){Cash=PlayerPrefs.GetInt("NeonCash",2500);if(player&&PlayerPrefs.HasKey("NeonPX"))player.position=new Vector3(PlayerPrefs.GetFloat("NeonPX"),1.1f,PlayerPrefs.GetFloat("NeonPZ"));}
 void Update(){if(Input.GetKeyDown(KeyCode.F5)||MobileControls.ConsumeSave())Save();}
 public void Save(){if(player){PlayerPrefs.SetFloat("NeonPX",player.position.x);PlayerPrefs.SetFloat("NeonPZ",player.position.z);}PlayerPrefs.SetInt("NeonCash",Cash);PlayerPrefs.Save();message="Game saved";}
 void OnGUI(){var title=new GUIStyle(GUI.skin.label){fontSize=22,fontStyle=FontStyle.Bold};title.normal.textColor=Color.white;var info=new GUIStyle(GUI.skin.label){fontSize=16};info.normal.textColor=Color.white;
 GUI.Label(new Rect(20,16,450,34),"NEON CITY  |  $"+Cash,title);string speed=VehicleInteraction.ActiveCar?"  |  "+Mathf.RoundToInt(VehicleInteraction.ActiveCar.SpeedKmh)+" KM/H":"";GUI.Label(new Rect(20,50,620,28),message,info);if(VehicleInteraction.ActiveCar){var speedStyle=new GUIStyle(title){fontSize=30,alignment=TextAnchor.MiddleRight};GUI.Label(new Rect(Screen.width-230,Screen.height-105,205,48),Mathf.RoundToInt(VehicleInteraction.ActiveCar.SpeedKmh)+" KM/H",speedStyle);} GUI.Label(new Rect(20,78,620,26),CashAndMissions.MissionText,info);if(!Application.isMobilePlatform)GUI.Label(new Rect(20,Screen.height-30,700,24),"WASD move/drive | SHIFT run | SPACE jump | F enter/exit | F5 save",info);}
}
}