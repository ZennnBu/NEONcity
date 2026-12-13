using UnityEngine;
namespace NeonCity {
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour {
 public float walkSpeed=3.8f, runSpeed=6.2f, jumpHeight=1.2f, gravity=-22f;
 Transform cam; CharacterController cc; Vector3 fall;
 public Transform CameraTransform { set { cam=value; } }
 void Awake(){ cc=GetComponent<CharacterController>(); if(transform.childCount==0) BuildVisibleBody(); }
 void Update(){
  if(VehicleInteraction.IsPlayerDriving) return;
  Vector2 m=MobileControls.Move; Vector2 input=Vector2.ClampMagnitude(new Vector2(m.x+Input.GetAxisRaw("Horizontal"),m.y+Input.GetAxisRaw("Vertical")),1);
  Transform c=cam!=null?cam:Camera.main.transform;
  Vector3 f=Vector3.ProjectOnPlane(c.forward,Vector3.up).normalized, r=Vector3.ProjectOnPlane(c.right,Vector3.up).normalized;
  Vector3 d=f*input.y+r*input.x;
  if(d.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),14*Time.deltaTime);
  cc.Move(d*(Input.GetKey(KeyCode.LeftShift)||MobileControls.RunHeld?runSpeed:walkSpeed)*Time.deltaTime);
  if(cc.isGrounded&&fall.y<0) fall.y=-2;
  if(cc.isGrounded&&(Input.GetKeyDown(KeyCode.Space)||MobileControls.ConsumeJump())) fall.y=Mathf.Sqrt(jumpHeight*-2*gravity);
  fall.y+=gravity*Time.deltaTime; cc.Move(fall*Time.deltaTime);
 }
 void BuildVisibleBody(){
  Part(PrimitiveType.Capsule,"Body",new Vector3(0,0,0),new Vector3(.62f,.88f,.36f),new Color(.08f,.16f,.25f));
  Part(PrimitiveType.Sphere,"Head",new Vector3(0,1.05f,0),new Vector3(.34f,.36f,.34f),new Color(.72f,.48f,.32f));
  Part(PrimitiveType.Capsule,"LeftArm",new Vector3(-.43f,.12f,0),new Vector3(.2f,.62f,.2f),new Color(.12f,.22f,.32f));
  Part(PrimitiveType.Capsule,"RightArm",new Vector3(.43f,.12f,0),new Vector3(.2f,.62f,.2f),new Color(.12f,.22f,.32f));
  Part(PrimitiveType.Capsule,"LeftLeg",new Vector3(-.17f,-.62f,0),new Vector3(.23f,.68f,.25f),new Color(.12f,.12f,.16f));
  Part(PrimitiveType.Capsule,"RightLeg",new Vector3(.17f,-.62f,0),new Vector3(.23f,.68f,.25f),new Color(.12f,.12f,.16f));
 }
 void Part(PrimitiveType t,string n,Vector3 p,Vector3 s,Color color){
  var o=GameObject.CreatePrimitive(t); o.name=n; o.transform.SetParent(transform,false); o.transform.localPosition=p; o.transform.localScale=s;
  var col=o.GetComponent<Collider>(); if(col) Destroy(col);
  var sh=Shader.Find("Universal Render Pipeline/Lit"); if(sh==null) sh=Shader.Find("Standard");
  var mat=new Material(sh); mat.color=color; o.GetComponent<Renderer>().material=mat;
 }
}
}