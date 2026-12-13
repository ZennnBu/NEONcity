using UnityEngine;

namespace NeonCity {
 public class CityAtmosphereBuilder : MonoBehaviour {
  public bool buildOnStart = true;
  void Start() { if (buildOnStart && transform.childCount == 0) Build(); }

  [ContextMenu("Build City Atmosphere")]
  public void Build() {
   // Wider pedestrian promenade and beach-side details.
   Box("Beach Promenade", new Vector3(0, .02f, -103), new Vector3(250, .16f, 8), new Color(.68f,.57f,.43f));
   Box("Ocean Horizon", new Vector3(0, -.12f, -126), new Vector3(270,.18f,38), new Color(.025f,.22f,.34f));
   for (int i=-5;i<=5;i++) {
    float z=i*20;
    StreetLamp(new Vector3(-11,0,z));
    StreetLamp(new Vector3(11,0,z));
    if (i%2==0) Bench(new Vector3(-8,0,z+5));
   }
   for (int i=0;i<5;i++) {
    float z=28+i*34;
    HotelBlock(new Vector3(-39,0,z), 15+i%2*5, 20+i%3*5, new Color(.25f,.3f,.4f));
    HotelBlock(new Vector3(39,0,z), 17+i%2*4, 22+i%3*5, new Color(.38f,.29f,.3f));
   }
   LifeguardTower(new Vector3(-23,0,-105));
   FerrisWheel(new Vector3(26,0,-112));
  }

  void StreetLamp(Vector3 p) {
   Part(PrimitiveType.Cylinder,"Street Lamp Pole",p+Vector3.up*3,new Vector3(.09f,3,.09f),new Color(.08f,.1f,.13f));
   Part(PrimitiveType.Cube,"Lamp Arm",p+new Vector3(.45f,5.8f,0),new Vector3(1,.08f,.08f),new Color(.08f,.1f,.13f));
   var bulb=Part(PrimitiveType.Sphere,"Warm Street Light",p+new Vector3(.9f,5.65f,0),new Vector3(.28f,.16f,.28f),new Color(1,.68f,.32f));
   var light=bulb.AddComponent<Light>(); light.type=LightType.Point; light.range=10; light.intensity=.8f; light.color=new Color(1,.55f,.25f);
  }
  void Bench(Vector3 p) {
   Part(PrimitiveType.Cube,"Promenade Bench Seat",p+new Vector3(0,.55f,0),new Vector3(2,.14f,.55f),new Color(.28f,.16f,.1f));
   Part(PrimitiveType.Cube,"Promenade Bench Back",p+new Vector3(0,1,.23f),new Vector3(2,.8f,.12f),new Color(.3f,.18f,.12f));
   for(int x=-1;x<=1;x+=2) Part(PrimitiveType.Cube,"Bench Leg",p+new Vector3(x*.75f,.25f,0),new Vector3(.12f,.5f,.45f),new Color(.12f,.13f,.15f));
  }
  void HotelBlock(Vector3 p,float width,float height,Color tint) {
   Part(PrimitiveType.Cube,"Coastal Hotel",p+new Vector3(0,height/2,0),new Vector3(width,height,15),tint);
   for(int y=2;y<height-1;y+=3) for(float x=-width/2+2;x<width/2-1;x+=3) {
    Part(PrimitiveType.Cube,"Hotel Window",p+new Vector3(x,y,7.58f),new Vector3(1.25f,1.45f,.08f),new Color(.12f,.55f,.66f));
   }
   var sign=Part(PrimitiveType.Cube,"Neon Hotel Sign",p+new Vector3(0,height*.72f,7.72f),new Vector3(width*.65f,1.1f,.12f),new Color(.9f,.12f,.65f));
   var l=sign.AddComponent<Light>(); l.type=LightType.Point; l.range=12; l.intensity=.65f; l.color=new Color(.9f,.08f,.55f);
  }
  void LifeguardTower(Vector3 p) {
   Part(PrimitiveType.Cube,"Lifeguard Tower Deck",p+new Vector3(0,2.8f,0),new Vector3(5,.35f,4),new Color(.83f,.77f,.62f));
   Part(PrimitiveType.Cube,"Lifeguard Cabin",p+new Vector3(0,4.1f,0),new Vector3(3.2f,2.4f,2.7f),new Color(.88f,.35f,.2f));
   for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2) Part(PrimitiveType.Cylinder,"Tower Support",p+new Vector3(x*1.8f,1.35f,z*1.3f),new Vector3(.12f,1.4f,.12f),new Color(.86f,.82f,.7f));
  }
  void FerrisWheel(Vector3 p) {
   var wheel=Part(PrimitiveType.Cylinder,"Ferris Wheel Frame",p+new Vector3(0,8,0),new Vector3(8,.35f,8),new Color(.12f,.18f,.24f));
   wheel.transform.rotation=Quaternion.Euler(90,0,0);
   for(int i=0;i<8;i++) {
    float a=i*Mathf.PI/4;
    var spoke=Part(PrimitiveType.Cube,"Ferris Wheel Spoke",p+new Vector3(Mathf.Cos(a)*4,8+Mathf.Sin(a)*4,0),new Vector3(.12f,8,.12f),new Color(.25f,.65f,.78f));
    spoke.transform.rotation=Quaternion.Euler(0,0,-a*Mathf.Rad2Deg);
    var pod=Part(PrimitiveType.Cube,"Ferris Wheel Gondola",p+new Vector3(Mathf.Cos(a)*7,8+Mathf.Sin(a)*7,0),new Vector3(1.1f,.85f,.8f),Color.HSVToRGB(i/8f,.7f,.9f));
   }
   Part(PrimitiveType.Cube,"Ferris Wheel Base",p+new Vector3(0,2,0),new Vector3(1,4,1),new Color(.16f,.19f,.23f));
  }
  GameObject Part(PrimitiveType type,string name,Vector3 pos,Vector3 scale,Color color) {
   var o=GameObject.CreatePrimitive(type); o.name=name; o.transform.SetParent(transform); o.transform.position=pos; o.transform.localScale=scale;
   var shader=Shader.Find("Universal Render Pipeline/Lit"); if(shader==null) shader=Shader.Find("Standard");
   o.GetComponent<Renderer>().material=new Material(shader){color=color}; return o;
  }
  void Box(string n,Vector3 p,Vector3 s,Color c) { Part(PrimitiveType.Cube,n,p,s,c); }
 }
}