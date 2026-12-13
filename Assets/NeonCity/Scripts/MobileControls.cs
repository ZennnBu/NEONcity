using UnityEngine;
namespace NeonCity {
public class MobileControls:MonoBehaviour {
 public static Vector2 Move{get;private set;} public static bool RunHeld{get;private set;}
 public static bool Gas{get;private set;} public static bool Brake{get;private set;} public static float Steering{get;private set;}
 public static bool CanBuyCar{get;set;}
 static bool jump,interact,save,police,buy; int finger=-1; Vector2 origin,current;
 public static bool ConsumeJump(){bool v=jump;jump=false;return v;}
 public static bool ConsumeInteract(){bool v=interact;interact=false;return v;}
 public static bool ConsumeSave(){bool v=save;save=false;return v;}
 public static bool ConsumePolice(){bool v=police;police=false;return v;}
 public static bool ConsumeBuy(){bool v=buy;buy=false;return v;}
 void Update(){
  Move=Vector2.zero;RunHeld=false;Gas=false;Brake=false;Steering=0;
  for(int i=0;i<Input.touchCount;i++){Touch t=Input.GetTouch(i);if(t.phase==TouchPhase.Began&&t.position.x<Screen.width*.43f&&finger==-1){finger=t.fingerId;origin=current=t.position;}if(t.fingerId==finger){if(t.phase==TouchPhase.Moved||t.phase==TouchPhase.Stationary)current=t.position;if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)finger=-1;}}
  if(finger!=-1)Move=Vector2.ClampMagnitude((current-origin)/85f,1);
  RunHeld=Move.magnitude>.82f;
  if(Input.GetKeyDown(KeyCode.F))interact=true;if(Input.GetKeyDown(KeyCode.Space))jump=true;
 }
 void OnGUI(){
  if(!Application.isMobilePlatform)return;
  float s=Mathf.Clamp(Screen.width/900f,.72f,1.15f);float w=104*s,h=48*s,g=9*s;float right=Screen.width-18*s;float bottom=Screen.height-18*s;
  GUIStyle st=new GUIStyle(GUI.skin.button){fontSize=Mathf.RoundToInt(14*s),fontStyle=FontStyle.Bold};
  GUIStyle small=new GUIStyle(st){fontSize=Mathf.RoundToInt(11*s)};
  GUI.Box(new Rect(18*s,bottom-112*s,122*s,94*s),"MOVE",new GUIStyle(GUI.skin.box){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.RoundToInt(13*s)});
  if(GUI.RepeatButton(new Rect(right-w,bottom-h,w,h),"GAS",st))Gas=true;
  if(GUI.RepeatButton(new Rect(right-2*w-g,bottom-h,w,h),"BRAKE",st))Brake=true;
  if(GUI.RepeatButton(new Rect(right-w,bottom-2*h-2*g,w,h),"RIGHT",small))Steering=1;
  if(GUI.RepeatButton(new Rect(right-2*w-g,bottom-2*h-2*g,w,h),"LEFT",small))Steering=-1;
  if(GUI.Button(new Rect(right-w,bottom-3*h-3*g,w,h),"JUMP",st))jump=true;
  if(GUI.Button(new Rect(right-2*w-g,bottom-3*h-3*g,w,h),"ENTER / EXIT",small))interact=true;
  if(GUI.RepeatButton(new Rect(18*s,bottom-2*h-3*g,122*s,h),"RUN",st))RunHeld=true;
  if(GUI.Button(new Rect(right-w,18*s,w,42*s),"SAVE",st))save=true;
  if(GUI.Button(new Rect(right-2*w-g,18*s,w,42*s),"PATROL",small))police=true;
  GUI.enabled=CanBuyCar;
  if(GUI.Button(new Rect(right-3*w-2*g,18*s,w,42*s),"BUY $5000",small))buy=true;
  GUI.enabled=true;
 }
}
}