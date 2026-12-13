using UnityEngine;
namespace NeonCity {
public class MobileControls:MonoBehaviour {
 public static Vector2 Move{get;private set;} public static bool RunHeld{get;private set;}
 public static bool Gas{get;private set;} public static bool Brake{get;private set;} public static float Steering{get;private set;}
 static bool jump,interact; int finger=-1; Vector2 origin,current;
 public static bool ConsumeJump(){bool v=jump;jump=false;return v;} public static bool ConsumeInteract(){bool v=interact;interact=false;return v;}
 void Update(){
  Move=Vector2.zero;RunHeld=false;Gas=false;Brake=false;Steering=0;
  for(int i=0;i<Input.touchCount;i++){
   Touch t=Input.GetTouch(i);
   if(t.phase==TouchPhase.Began&&t.position.x<Screen.width*.48f&&finger==-1){finger=t.fingerId;origin=current=t.position;}
   if(t.fingerId==finger){if(t.phase==TouchPhase.Moved||t.phase==TouchPhase.Stationary)current=t.position;if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)finger=-1;}
   if(t.position.x>Screen.width*.5f&&t.phase!=TouchPhase.Ended&&t.phase!=TouchPhase.Canceled){
    float nx=t.position.x/Screen.width, ny=t.position.y/Screen.height;
    if(ny<.34f){if(nx>.84f)Gas=true;else if(nx>.68f)Brake=true;else if(t.phase==TouchPhase.Began)interact=true;}
    else if(ny<.58f){if(nx>.78f&&t.phase==TouchPhase.Began)jump=true;else if(t.phase==TouchPhase.Began)interact=true;}
    Steering=Mathf.Clamp((nx-.72f)*4f,-1f,1f);
   }
  }
  if(finger!=-1)Move=Vector2.ClampMagnitude((current-origin)/90f,1);RunHeld=Move.magnitude>.85f;
  if(Input.GetKeyDown(KeyCode.F))interact=true;if(Input.GetKeyDown(KeyCode.Space))jump=true;
 }
 void OnGUI(){
  if(!Application.isMobilePlatform)return;float s=Mathf.Clamp(Screen.width/900f,.65f,1.15f);
  GUIStyle st=new GUIStyle(GUI.skin.box){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.RoundToInt(15*s)};st.normal.textColor=Color.white;
  GUI.Box(new Rect(20,Screen.height-145*s,125*s,120*s),"MOVE",st);
  GUI.Box(new Rect(Screen.width-145*s,Screen.height-135*s,120*s,55*s),"GAS",st);
  GUI.Box(new Rect(Screen.width-275*s,Screen.height-135*s,110*s,55*s),"BRAKE",st);
  GUI.Box(new Rect(Screen.width-145*s,Screen.height-205*s,110*s,55*s),"JUMP",st);
  GUI.Box(new Rect(Screen.width-275*s,Screen.height-205*s,110*s,55*s),"ENTER",st);
 }
}
}