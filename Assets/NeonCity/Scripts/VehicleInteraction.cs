using UnityEngine;
namespace NeonCity {
public class VehicleInteraction:MonoBehaviour {
 public PlayerMotor player; public ThirdPersonCamera cameraRig; public ArcadeCarController car;
 static ArcadeCarController active; public static ArcadeCarController ActiveCar=>active; public static bool IsPlayerDriving=>active!=null; public static bool IsDriving(ArcadeCarController c)=>active==c;
 void Update(){if(!(MobileControls.ConsumeInteract()||Input.GetKeyDown(KeyCode.F)))return;if(active!=null){Exit();return;}if(!player)return;ArcadeCarController nearest=null;float best=5.5f;foreach(var candidate in FindObjectsOfType<ArcadeCarController>()){float d=Vector3.Distance(player.transform.position,candidate.transform.position);if(d<best){best=d;nearest=candidate;}}if(nearest)Enter(nearest);}
 void Enter(ArcadeCarController chosen){active=chosen;player.gameObject.SetActive(false);if(cameraRig)cameraRig.target=chosen.transform;}
 void Exit(){if(!player||!active)return;Transform t=active.transform;player.transform.position=t.position+t.right*2.3f+Vector3.up*.2f;player.gameObject.SetActive(true);if(cameraRig)cameraRig.target=player.transform;active=null;}
}
}