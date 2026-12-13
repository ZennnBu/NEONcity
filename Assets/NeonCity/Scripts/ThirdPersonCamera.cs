using UnityEngine;
namespace NeonCity {
public class ThirdPersonCamera:MonoBehaviour {
 public Transform target; public Vector3 offset=new Vector3(0,3.1f,-5.6f); public float smooth=12f;
 float yaw,pitch=12f;
 void LateUpdate(){
  if(!target)return;
  if(Input.touchCount>0){Touch t=Input.GetTouch(Input.touchCount-1); if(t.phase==TouchPhase.Moved&&t.position.x>Screen.width*.42f){yaw+=t.deltaPosition.x*.12f; pitch=Mathf.Clamp(pitch-t.deltaPosition.y*.08f,-5,35);}}
  if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*3; pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,-5,35);}
  Quaternion rot=Quaternion.Euler(pitch,yaw+target.eulerAngles.y,0);
  Vector3 focus=target.position+Vector3.up*1.25f, desired=focus+rot*offset, dir=desired-focus;
  if(Physics.SphereCast(focus,.22f,dir.normalized,out RaycastHit hit,dir.magnitude,~0,QueryTriggerInteraction.Ignore)) desired=focus+dir.normalized*Mathf.Max(1.1f,hit.distance-.18f);
  transform.position=Vector3.Lerp(transform.position,desired,smooth*Time.deltaTime); transform.LookAt(focus);
 }
}
}