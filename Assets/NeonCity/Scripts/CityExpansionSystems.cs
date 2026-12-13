using UnityEngine;
namespace NeonCity {
public class CityExpansionSystems : MonoBehaviour {
 Transform player; Transform garage; GameObject police; int wanted; float patrolTimer; float missionTimer; int task; Vector3[] stops={new Vector3(32,0,32),new Vector3(-32,0,32),new Vector3(-32,0,-32)};
 void Start(){var p=GameObject.Find("PLAYER - VISIBLE");if(p)player=p.transform;BuildStreetDetails();BuildGarageDisplay();}
 void Update(){
  if(!player)return;
  if(Input.GetKeyDown(KeyCode.H)){wanted=wanted==0?1:0;GameHUDAndSave.AddCash(0);}
  if(Input.GetKeyDown(KeyCode.B)&&garage&&Vector3.Distance(player.position,garage.position)<9f)BuyGarageCar();
  if(wanted>0){patrolTimer-=Time.deltaTime;if(!police&&patrolTimer<=0)SpawnPatrol();if(police){Vector3 d=player.position-police.transform.position;d.y=0;police.transform.rotation=Quaternion.Slerp(police.transform.rotation,Quaternion.LookRotation(d),2.5f*Time.deltaTime);police.transform.position+=police.transform.forward*4.5f*Time.deltaTime;if(d.magnitude<5){wanted=0;Destroy(police);police=null;patrolTimer=12;}}}
  missionTimer+=Time.deltaTime;if(missionTimer>1.5f){missionTimer=0;if(Vector3.Distance(player.position,stops[task])<6){GameHUDAndSave.AddCash(250);task=(task+1)%stops.Length;}}
 }
 void SpawnPatrol(){police=GameObject.CreatePrimitive(PrimitiveType.Cube);police.name="City Patrol";police.transform.position=player.position+new Vector3(0,0,24);police.transform.localScale=new Vector3(2,.9f,3.5f);police.GetComponent<Renderer>().material.color=new Color(.04f,.12f,.3f);patrolTimer=2;}
 void BuyGarageCar(){if(GameHUDAndSave.Cash<5000)return;GameHUDAndSave.Cash-=5000;var car=GameObject.CreatePrimitive(PrimitiveType.Cube);car.name="Purchased Coupe";car.transform.position=player.position+player.right*4+player.forward*2;car.transform.localScale=new Vector3(2,1,4);car.GetComponent<Renderer>().material.color=new Color(.05f,.55f,.72f);var rb=car.AddComponent<Rigidbody>();rb.mass=1050;var drive=car.AddComponent<ArcadeCarController>();var art=car.AddComponent<CarVisualBuilder>();art.paint=new Color(.05f,.55f,.72f);var trigger=car.AddComponent<SphereCollider>();trigger.isTrigger=true;trigger.radius=3.5f;}
 void BuildGarageDisplay(){var shop=GameObject.CreatePrimitive(PrimitiveType.Cube);shop.name="GARAGE - press B nearby";garage=shop.transform;shop.transform.position=new Vector3(12,2,12);shop.transform.localScale=new Vector3(7,4,2);shop.GetComponent<Renderer>().material.color=new Color(.05f,.32f,.38f);}
 void BuildStreetDetails(){
  for(int i=-4;i<=4;i++){var lamp=GameObject.CreatePrimitive(PrimitiveType.Cylinder);lamp.name="Street Lamp";lamp.transform.position=new Vector3(11,3,i*22);lamp.transform.localScale=new Vector3(.12f,3,.12f);lamp.GetComponent<Renderer>().material.color=new Color(.15f,.15f,.17f);var bulb=GameObject.CreatePrimitive(PrimitiveType.Sphere);bulb.name="Lamp Glow";bulb.transform.position=new Vector3(11,6.1f,i*22);bulb.transform.localScale=Vector3.one*.35f;bulb.GetComponent<Renderer>().material.color=new Color(1,.78f,.38f);}
  for(int i=-3;i<=3;i++){var signal=GameObject.CreatePrimitive(PrimitiveType.Cube);signal.name="Traffic Signal";signal.transform.position=new Vector3(10,3,i*28+8);signal.transform.localScale=new Vector3(.35f,2,.35f);signal.GetComponent<Renderer>().material.color=new Color(.12f,.12f,.12f);var light=GameObject.CreatePrimitive(PrimitiveType.Sphere);light.name="Signal Light";light.transform.position=signal.transform.position+Vector3.up*.55f;light.transform.localScale=Vector3.one*.28f;light.GetComponent<Renderer>().material.color=(i%2==0)?Color.green:Color.red;}
 }
 void OnGUI(){if(!Application.isMobilePlatform)return;GUIStyle s=new GUIStyle(GUI.skin.box){fontSize=14,alignment=TextAnchor.MiddleCenter};s.normal.textColor=Color.white;GUI.Label(new Rect(18,112,220,26),"GARAGE: B | POLICE TEST: H",s);}
}
}