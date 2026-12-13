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
  // Original NEON CITY streetwear: teal varsity jacket, ivory tee, slate cargos.
  Color jacket=new Color(.025f,.31f,.34f), sleeve=new Color(.04f,.22f,.27f), tee=new Color(.88f,.82f,.68f);
  Color pants=new Color(.105f,.14f,.19f), skin=new Color(.57f,.34f,.23f), trim=new Color(.94f,.39f,.16f);
  Part(PrimitiveType.Capsule,"Teal Varsity Jacket",new Vector3(0,0,0),new Vector3(.66f,.9f,.39f),jacket);
  Part(PrimitiveType.Capsule,"Ivory T Shirt",new Vector3(0,.02f,.195f),new Vector3(.34f,.65f,.035f),tee);
  Part(PrimitiveType.Cube,"Orange Jacket Zip",new Vector3(0,.05f,.235f),new Vector3(.025f,.72f,.018f),trim);
  Part(PrimitiveType.Cube,"Varsity Hem Stripe",new Vector3(0,-.72f,.02f),new Vector3(.62f,.055f,.38f),tee);
  Part(PrimitiveType.Cube,"Varsity Hem Orange Line",new Vector3(0,-.65f,.02f),new Vector3(.64f,.035f,.39f),trim);
  Part(PrimitiveType.Cube,"Left Cuff",new Vector3(-.43f,-.43f,.015f),new Vector3(.22f,.12f,.23f),tee);
  Part(PrimitiveType.Cube,"Right Cuff",new Vector3(.43f,-.43f,.015f),new Vector3(.22f,.12f,.23f),tee);
  Part(PrimitiveType.Cube,"Left Sleeve Stripe",new Vector3(-.43f,.27f,.015f),new Vector3(.225f,.06f,.23f),trim);
  Part(PrimitiveType.Cube,"Right Sleeve Stripe",new Vector3(.43f,.27f,.015f),new Vector3(.225f,.06f,.23f),trim);
  Part(PrimitiveType.Cube,"NEON City Chest Patch",new Vector3(-.2f,.35f,.21f),new Vector3(.16f,.18f,.035f),trim);
  Part(PrimitiveType.Cube,"Cargo Belt",new Vector3(0,-.31f,.015f),new Vector3(.48f,.08f,.29f),new Color(.055f,.065f,.08f));
  Part(PrimitiveType.Cube,"Left Cargo Flap",new Vector3(-.29f,-.52f,.17f),new Vector3(.14f,.08f,.035f),sleeve);
  Part(PrimitiveType.Cube,"Right Cargo Flap",new Vector3(.29f,-.52f,.17f),new Vector3(.14f,.08f,.035f),sleeve);
  Part(PrimitiveType.Sphere,"Head",new Vector3(0,1.05f,0),new Vector3(.34f,.36f,.34f),skin);
  Part(PrimitiveType.Sphere,"Curly Hair",new Vector3(0,1.22f,-.015f),new Vector3(.37f,.2f,.36f),new Color(.075f,.045f,.035f));
  Part(PrimitiveType.Cube,"Orange Cap Visor",new Vector3(0,1.19f,.2f),new Vector3(.38f,.045f,.22f),trim);
  Part(PrimitiveType.Capsule,"Left Sleeve",new Vector3(-.43f,.12f,0),new Vector3(.21f,.62f,.22f),sleeve);
  Part(PrimitiveType.Capsule,"Right Sleeve",new Vector3(.43f,.12f,0),new Vector3(.21f,.62f,.22f),sleeve);
  Part(PrimitiveType.Sphere,"Left Hand",new Vector3(-.43f,-.27f,.015f),new Vector3(.16f,.16f,.16f),skin);
  Part(PrimitiveType.Sphere,"Right Hand",new Vector3(.43f,-.27f,.015f),new Vector3(.16f,.16f,.16f),skin);
  Part(PrimitiveType.Capsule,"Left Cargo Pants",new Vector3(-.17f,-.62f,0),new Vector3(.24f,.68f,.26f),pants);
  Part(PrimitiveType.Capsule,"Right Cargo Pants",new Vector3(.17f,-.62f,0),new Vector3(.24f,.68f,.26f),pants);
  Part(PrimitiveType.Cube,"Left Cargo Pocket",new Vector3(-.29f,-.57f,.12f),new Vector3(.12f,.22f,.08f),new Color(.16f,.2f,.25f));
  Part(PrimitiveType.Cube,"Right Cargo Pocket",new Vector3(.29f,-.57f,.12f),new Vector3(.12f,.22f,.08f),new Color(.16f,.2f,.25f));
  Part(PrimitiveType.Cube,"Left Sneaker",new Vector3(-.17f,-.99f,.07f),new Vector3(.27f,.13f,.4f),new Color(.92f,.88f,.78f));
  Part(PrimitiveType.Cube,"Right Sneaker",new Vector3(.17f,-.99f,.07f),new Vector3(.27f,.13f,.4f),new Color(.92f,.88f,.78f));
  Part(PrimitiveType.Cube,"Left Sneaker Accent",new Vector3(-.17f,-.94f,.23f),new Vector3(.25f,.035f,.08f),trim);
  Part(PrimitiveType.Cube,"Right Sneaker Accent",new Vector3(.17f,-.94f,.23f),new Vector3(.25f,.035f,.08f),trim);
 }
 void Part(PrimitiveType t,string n,Vector3 p,Vector3 s,Color color){
  var o=GameObject.CreatePrimitive(t); o.name=n; o.transform.SetParent(transform,false); o.transform.localPosition=p; o.transform.localScale=s;
  var col=o.GetComponent<Collider>(); if(col) Destroy(col);
  var sh=Shader.Find("Universal Render Pipeline/Lit"); if(sh==null) sh=Shader.Find("Standard");
  var mat=new Material(sh); mat.color=color; o.GetComponent<Renderer>().material=mat;
 }
}
}