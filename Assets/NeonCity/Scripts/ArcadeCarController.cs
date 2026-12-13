using UnityEngine;
namespace NeonCity {
[RequireComponent(typeof(Rigidbody))]
public class ArcadeCarController:MonoBehaviour {
 public float acceleration=16,reversePower=8,turnSpeed=75,maxSpeed=24; Rigidbody rb;
 public float SpeedKmh=>rb?rb.velocity.magnitude*3.6f:0;
 void Awake(){rb=GetComponent<Rigidbody>();rb.mass=1100;rb.drag=.12f;rb.angularDrag=2.8f;rb.centerOfMass=new Vector3(0,-.45f,0);}
 void FixedUpdate(){
  if(!VehicleInteraction.IsDriving(this))return;
  float gas=(Input.GetKey(KeyCode.W)||MobileControls.Gas?1:0)-(Input.GetKey(KeyCode.S)||MobileControls.Brake?1:0);
  float steer=Input.GetAxisRaw("Horizontal")+MobileControls.Steering;
  if(rb.velocity.magnitude<maxSpeed||gas<0)rb.AddForce(transform.forward*(gas>=0?acceleration:reversePower)*gas,ForceMode.Acceleration);
  if(rb.velocity.sqrMagnitude>.3f)rb.MoveRotation(rb.rotation*Quaternion.Euler(0,steer*turnSpeed*Mathf.Clamp01(rb.velocity.magnitude/3)*Time.fixedDeltaTime,0));
 }
}
}