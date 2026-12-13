using UnityEngine;
namespace NeonCity {
public class CityWorldBuilder:MonoBehaviour {
 public bool buildOnStart=true; void Start(){if(buildOnStart&&transform.childCount==0)Build();}
 [ContextMenu("Build Neon City")] public void Build(){
  Box("Ground",new Vector3(0,-.6f,0),new Vector3(260,1,260),new Color(.22f,.34f,.31f));
  Box("Main Boulevard",new Vector3(0,-.02f,0),new Vector3(18,.12f,230),new Color(.12f,.12f,.14f));
  Box("Cross Avenue",new Vector3(0,.02f,0),new Vector3(230,.12f,16),new Color(.12f,.12f,.14f));
  for(int i=-5;i<=5;i++){Box("Road Mark",new Vector3(0,.05f,i*19),new Vector3(.2f,.025f,7),new Color(.95f,.82f,.55f));Box("Road Mark",new Vector3(i*19,.05f,0),new Vector3(7,.025f,.2f),new Color(.95f,.82f,.55f));}
  for(int z=0;z<5;z++)for(int x=-3;x<=3;x++){if(Mathf.Abs(x)<2&&z==0)continue;float h=8+Mathf.Abs((x*13+z*7)%17);Vector3 p=new Vector3(x*26,h/2,34+z*30);Box("Building",p,new Vector3(13,h,14),Color.Lerp(new Color(.24f,.28f,.34f),new Color(.62f,.43f,.31f),Mathf.Abs((x+z)%4)/4f));}
  for(int z=-4;z<=4;z++){Palm(new Vector3(-14,0,z*23));Palm(new Vector3(14,0,z*23));}
  Box("Ocean",new Vector3(0,-.3f,-112),new Vector3(260,.2f,32),new Color(.05f,.35f,.48f));
  RenderSettings.ambientLight=new Color(.5f,.5f,.58f);
 }
 void Box(string n,Vector3 p,Vector3 s,Color c){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(transform);o.transform.position=p;o.transform.localScale=s;var sh=Shader.Find("Universal Render Pipeline/Lit");if(sh==null)sh=Shader.Find("Standard");var m=new Material(sh);m.color=c;o.GetComponent<Renderer>().material=m;}
 void Palm(Vector3 p){var t=GameObject.CreatePrimitive(PrimitiveType.Cylinder);t.name="Palm Trunk";t.transform.SetParent(transform);t.transform.position=p+Vector3.up*3;t.transform.localScale=new Vector3(.38f,3,.38f);t.GetComponent<Renderer>().material.color=new Color(.35f,.2f,.11f);for(int i=0;i<5;i++){var l=GameObject.CreatePrimitive(PrimitiveType.Capsule);l.name="Palm Leaf";l.transform.SetParent(transform);l.transform.position=p+Vector3.up*6+Quaternion.Euler(0,i*72,0)*new Vector3(0,0,2.2f);l.transform.rotation=Quaternion.Euler(0,i*72,35);l.transform.localScale=new Vector3(.18f,1.5f,.45f);l.GetComponent<Renderer>().material.color=new Color(.12f,.34f,.18f);}}
}
}