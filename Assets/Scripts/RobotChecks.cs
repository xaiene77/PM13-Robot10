using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class RobotChecks : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-robotQA")>=0){
    Application.runInBackground=true;
    new GameObject("RobotChecks").AddComponent<RobotChecks>();
  }
 }
 GameManager g;
 Rigidbody2D rb;
 string dir;
 int failed;
 void Check(bool good,string title){
  string msg=(good?"PASS ":"FAIL ")+title+"   ["+g.Progress+"/5, lives="+g.Lives+"]";
  File.AppendAllText(dir+"/results.txt",msg+"\n"); Debug.Log(msg); if(!good)failed++;
 }
 void Press(string n){GameObject.Find(n).GetComponent<Button>().onClick.Invoke();}
 IEnumerator Touch(Transform obj){
  rb.position=obj.position;
  yield return new WaitForFixedUpdate();yield return null;yield return null;
 }
 IEnumerator Snap(int i){return Target(i,1280,720);}
 IEnumerator Target(int i,int w,int h){
  var c=Camera.main;var canvas=g.hud.GetComponent<Canvas>();
  var rt=new RenderTexture(w,h,24);
  c.targetTexture=rt;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=c;canvas.planeDistance=1;
  RobotView.TestWidth=w;RobotView.TestHeight=h;
  yield return null;yield return null;yield return new WaitForEndOfFrame();
  Canvas.ForceUpdateCanvases();c.Render();var prev=RenderTexture.active;RenderTexture.active=rt;
  var tex=new Texture2D(w,h,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
  File.WriteAllBytes(dir+"/"+i+".png",tex.EncodeToPNG());
  var rect=canvas.GetComponent<RectTransform>().rect;
  if(i>=11&&i<=13)Check(Mathf.Abs(rect.width-w)<2&&Mathf.Abs(rect.height-h)<2,"Canvas "+w+"x"+h+" actual "+rect);
  RenderTexture.active=prev;canvas.renderMode=RenderMode.ScreenSpaceOverlay;c.targetTexture=null;RobotView.TestWidth=RobotView.TestHeight=0;Destroy(rt);Destroy(tex);
  yield return null;
 }
 IEnumerator Start(){
  yield return null;yield return null;
  dir=Path.GetFullPath(Application.dataPath+"/../../Evidence");Directory.CreateDirectory(dir);
  g=GameManager.Instance;rb=g.player.GetComponent<Rigidbody2D>();
  File.WriteAllText(dir+"/results.txt",System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+" Unity "+Application.unityVersion+" "+Application.platform+" "+g.gameObject.scene.path+"\n");
  Check(g.variantNumber==10&&g.Current.mode==1&&g.Current.target==5&&g.Current.capacity==0&&!g.Current.resource&&g.screens.mainMenuPanel.activeSelf,"Student v10 mode 1 target 5 capacity 0 resource false");
  for(int n=0;n<5;n++)Check(Resources.Load<AudioClip>("S"+n)!=null,"Audio S"+n);
  yield return Snap(7);
  Press("PlayButton");yield return null;var home=rb.position;
  Check(g.IsPlaying&&g.Progress==0&&g.Lives==3,"Start"); yield return Snap(2);
  var key=GameObject.Find("Direction-3").GetComponent<DirectionalButton>();key.OnPointerDown(null);
  yield return new WaitForSeconds(.16f);key.OnPointerUp(null);
  Check(rb.position.x>home.x&&g.MobileDirection==Vector2.zero,"Direction right, release");
  yield return Touch(g.items[1].transform);Check(g.Progress==0&&g.items[1].gameObject.activeSelf&&g.hud.hintText.text.Contains("№1"),"Item-2 "+g.hud.hintText.text);rb.position=new Vector2(-3.4f,2.4f);yield return new WaitForFixedUpdate();yield return new WaitForSeconds(.1f);yield return Snap(5);
  var terminal=GameObject.Find("Exit").transform;
  yield return Touch(terminal);Check(g.IsPlaying&&!g.Won&&g.Progress==0,"Early Exit "+g.hud.hintText.text);yield return Snap(16);
  yield return Touch(g.items[0].transform);Check(g.Progress==1&&!g.items[0].gameObject.activeSelf&&g.hud.hintText.text.Contains("№2"),"Item-1 "+g.hud.hintText.text);yield return Snap(4);
  Press("PauseButton");yield return null;var pos=rb.position;yield return new WaitForSecondsRealtime(.18f);
  Check(!g.IsPlaying&&Time.timeScale==0&&pos==rb.position,"Pause");yield return Snap(8);
  Press("ResumeButton");Check(g.IsPlaying&&g.Progress==1&&Time.timeScale==1,"Resume");
  for(int i=1;i<5;i++){
   yield return Touch(g.items[i].transform);Check(g.Progress==i+1,"Item-"+(i+1));
   if(i==2){yield return Snap(6);yield return Target(11,1280,720);yield return Target(12,1920,1080);yield return Target(13,720,1280);}
  }
  yield return Touch(g.items[5].transform);Check(g.Progress==5&&g.items[5].gameObject.activeSelf&&g.IsPlaying,"Item-6 "+g.hud.hintText.text);yield return Snap(17);
  yield return Touch(terminal);Check(g.Won&&!g.IsPlaying,"Exit win");yield return Snap(9);
  Press("RestartButton");yield return null;Check(ResetOK(home),"Reset after win");
  yield return Touch(g.items[0].transform);Press("PauseButton");yield return null;Press("MenuButton");yield return null;
  Check(g.screens.mainMenuPanel.activeSelf&&g.Progress==0&&g.Lives==3,"Menu reset");Press("PlayButton");yield return null;
  for(int i=1;i<=3;i++){
   if(i>1)yield return new WaitForSeconds(1.15f);
   yield return Touch(GameObject.Find("Hazard-"+i).transform);Check(g.Lives==3-i,"Hazard-"+i);if(i==1){yield return Snap(18);g.HitHazard();Check(g.Lives==2,"Immunity");}
  }
  Check(!g.Won&&!g.IsPlaying&&g.Lives==0,"Defeat");yield return Snap(10);
  Press("RestartButton");yield return null;Check(ResetOK(home),"Reset after defeat");yield return Snap(19);
  yield return Move(0,1.0f); yield return Move(3,3.8f);Check(g.Progress==5&&g.Lives==3,"Direct route by controls 1..5");
  yield return Move(0,2.3f);yield return Move(3,6.7f);
  Check(g.Won&&g.Lives==3,"Full route using Direction buttons, no teleport");
  File.AppendAllText(dir+"/results.txt","Failures: "+failed+"\n");Application.Quit(failed);
 }
 IEnumerator Move(int idx,float target){
  var key=GameObject.Find("Direction-"+idx).GetComponent<DirectionalButton>();
  key.OnPointerDown(null);
  float until=Time.realtimeSinceStartup+4;while(Time.realtimeSinceStartup<until&&g.IsPlaying&&(idx==0?rb.position.y:rb.position.x)<target-.045f)yield return null;
  Debug.Log("MOVE "+idx+" "+rb.position);
  key.OnPointerUp(null); yield return null;
 }
 bool ResetOK(Vector2 home){return g.Progress==0&&g.Lives==3&&!g.Won&&g.IsPlaying&&rb.position==home&&System.Array.TrueForAll(g.items,x=>x.gameObject.activeSelf);}
}