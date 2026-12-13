using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using NeonCity;
namespace NeonCity.Editor {
public static class NeonCitySetup {
 [MenuItem("Neon City/Generate Playable Demo Scene")]
 public static void Generate(){
  if(!AssetDatabase.IsValidFolder("Assets/Scenes"))AssetDatabase.CreateFolder("Assets","Scenes");
  Scene scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);scene.name="NeonCity_Playable";
  Camera cam=Camera.main;cam.transform.position=new Vector3(0,3.5f,-7);cam.gameObject.AddComponent<ThirdPersonCamera>();
  var world=new GameObject("NeonCity World");world.AddComponent<CityWorldBuilder>();world.AddComponent<CityAtmosphereBuilder>();
  var player=new GameObject("PLAYER - VISIBLE");player.transform.position=new Vector3(0,1.1f,-8);
  var cc=player.AddComponent<CharacterController>();cc.height=2;cc.radius=.34f;cc.center=Vector3.zero;
  var motor=player.AddComponent<PlayerMotor>();motor.CameraTransform=cam.transform;player.AddComponent<PlayerAnimation>();
  var car=GameObject.CreatePrimitive(PrimitiveType.Cube);car.name="Starter Car";car.transform.position=new Vector3(5,.8f,-5);car.transform.localScale=new Vector3(2.1f,1,4);car.GetComponent<Renderer>().material.color=new Color(.72f,.08f,.12f);
  car.AddComponent<Rigidbody>();car.AddComponent<ArcadeCarController>();car.AddComponent<CarVisualBuilder>();var trigger=car.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.radius=3.4f;
  var cameraRig=cam.GetComponent<ThirdPersonCamera>();cameraRig.target=player.transform;
  var interaction=new GameObject("Vehicle Interaction").AddComponent<VehicleInteraction>();interaction.player=motor;interaction.cameraRig=cameraRig;interaction.car=car.GetComponent<ArcadeCarController>();
  new GameObject("Mobile Controls").AddComponent<MobileControls>();
  var worldSystems=new GameObject("City Systems");worldSystems.AddComponent<TrafficAndPedestrians>();worldSystems.AddComponent<CashAndMissions>();var radar=worldSystems.AddComponent<DayNightAndRadar>();radar.player=player.transform;worldSystems.AddComponent<CityExpansionSystems>();
  var hud=new GameObject("Game HUD and Save").AddComponent<GameHUDAndSave>();hud.player=player.transform;hud.car=car.GetComponent<ArcadeCarController>();
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/NeonCity_Playable.unity",true)};
  EditorSceneManager.SaveScene(scene,"Assets/Scenes/NeonCity_Playable.unity");AssetDatabase.SaveAssets();Selection.activeGameObject=player;
  if(!Application.isBatchMode) EditorUtility.DisplayDialog("NEON CITY","Playable demo scene created. Press Play. Player is built from visible 3D body parts until a final character model is added.","OK");
 }
}
}