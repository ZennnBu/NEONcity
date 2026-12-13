using UnityEngine;
namespace NeonCity {
public class VehicleInteraction:MonoBehaviour {
 public PlayerMotor player; public ThirdPersonCamera cameraRig; public ArcadeCarController car;
 static ArcadeCarController active; public static bool IsPlayerDriving=>active!=null; public static bool IsDriving(ArcadeCarController c)=>active==c;
 void Update(){if(MobileControls.ConsumeInteract()||Input.GetKeyDown(KeyCode.F)){if(active!=null)Exit();else if(player&&car&&Vector3.Distance(player.transform.position,car.transform.position)<5.5f)Enter();}}
 void Enter(){active=car;player.gameObject.SetActive(false);if(cameraRig)cameraRig.target=car.transform;}
 void Exit(){if(!player||!active)return;Transform t=active.transform;player.transform.position=t.position+t.right*2.3f+Vector3.up*.2f;player.gameObject.SetActive(true);if(cameraRig)cameraRig.target=player.transform;active=null;}
}
}