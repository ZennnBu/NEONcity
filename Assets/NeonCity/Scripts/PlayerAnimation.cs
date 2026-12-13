using UnityEngine;

namespace NeonCity {
 public class PlayerAnimation : MonoBehaviour {
  Transform leftArm,rightArm,leftLeg,rightLeg,body,head;
  float phase;
  Vector3 bodyStart,headStart;
  void Start() {
   leftArm=transform.Find("Left Sleeve");
   rightArm=transform.Find("Right Sleeve");
   leftLeg=transform.Find("Left Cargo Pants");
   rightLeg=transform.Find("Right Cargo Pants");
   body=transform.Find("Teal Varsity Jacket");
   head=transform.Find("Head");
   if(body) bodyStart=body.localPosition;
   if(head) headStart=head.localPosition;
  }
  void Update() {
   float move=MobileControls.Move.magnitude;
   float keyboard=Mathf.Abs(Input.GetAxisRaw("Vertical"))+Mathf.Abs(Input.GetAxisRaw("Horizontal"));
   float amount=Mathf.Clamp01(Mathf.Max(move,keyboard));
   bool running=MobileControls.RunHeld||Input.GetKey(KeyCode.LeftShift);
   phase+=Time.deltaTime*(amount>.08f?(running?15f:10f):2f);
   float swing=Mathf.Sin(phase)*(running?42f:27f)*amount;
   if(leftArm) leftArm.localRotation=Quaternion.Euler(swing,0,-5);
   if(rightArm) rightArm.localRotation=Quaternion.Euler(-swing,0,5);
   if(leftLeg) leftLeg.localRotation=Quaternion.Euler(-swing*.8f,0,0);
   if(rightLeg) rightLeg.localRotation=Quaternion.Euler(swing*.8f,0,0);
   if(body) body.localPosition=bodyStart+Vector3.up*(Mathf.Abs(Mathf.Sin(phase*2))*amount*.045f);
   if(head) head.localPosition=headStart+Vector3.up*(Mathf.Abs(Mathf.Sin(phase*2))*amount*.02f);
  }
 }
}