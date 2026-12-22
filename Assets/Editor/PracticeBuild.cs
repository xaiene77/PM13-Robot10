using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
public static class PracticeBuild {
 public static void Prepare(){
  var scene=EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
  var g=GameObject.Find("GameManager").GetComponent<GameManager>();
  g.variantNumber=10; var t=g.theme;
  Color C(string code){ColorUtility.TryParseHtmlString("#"+code,out Color col);return col;}
  t.background=C("081729");t.surface=C("142C46");t.player=C("57CCFF");t.target=C("FFBC42");t.danger=C("FF7758");t.success=C("60EDC5");t.accent=C("277DB3");t.Apply();
  g.audioFeedback.GetComponent<AudioSource>().playOnAwake=false;
  var au=g.audioFeedback;au.collectClip=Resources.Load<AudioClip>("S0");au.warningClip=Resources.Load<AudioClip>("S1");au.successClip=Resources.Load<AudioClip>("S2");au.failureClip=Resources.Load<AudioClip>("S3");
  void Art(GameObject go,string n){
    var sr=go.GetComponent<SpriteRenderer>();sr.sprite=Resources.Load<Sprite>(n);sr.color=Color.white;
    if(!sr.sprite)throw new System.Exception(n);
  }
  Art(g.player.gameObject,"Bot");Art(GameObject.Find("Exit"),"Port");
  GameObject.Find("ExitLabel").GetComponent<TextMesh>().text="ТЕРМИНАЛ";
  for(int i=1;i<=3;i++)Art(GameObject.Find("Hazard-"+i),"Danger");
  for(int i=0;i<6;i++)Art(g.items[i].transform.Find("Visual").gameObject,i==0?"On":i==5?"Spare":"Off");
  g.hud.SetGoal("Команды робота","Активируйте команды от 1 до 5 по порядку. Войдите в терминал.");
  g.hud.ShowProgress("Команды робота","Выполнено 0 / 5",3);
  g.hud.hintText.text="Начните с команды №1.";
  var play=GameObject.Find("PlayButton");play.GetComponentInChildren<UnityEngine.UI.Text>().text="НАЧАТЬ";
  var btn=play.GetComponent<UnityEngine.UI.Button>();var cb=btn.colors;cb.normalColor=C("1479B8");btn.colors=cb;
  void Save(GameObject go,string n){
    var obj=PrefabUtility.SaveAsPrefabAsset(go,"Assets/Prefabs/"+n+".prefab");
    if(!obj)throw new System.Exception(n);
    Debug.Log("PREFAB "+n+" "+go.name+" components="+obj.GetComponentsInChildren<Component>(true).Length);
  }
  Save(g.player.gameObject,"Player");Save(g.items[0].gameObject,"Item");Save(GameObject.Find("Hazard-1"),"Hazard");
  var copy=Object.Instantiate(play,play.transform.parent);copy.name="Button";
  copy.GetComponent<UnityEngine.UI.Button>().onClick=new UnityEngine.UI.Button.ButtonClickedEvent();
  copy.AddComponent<RobotStart>();Save(copy,"Button");Object.DestroyImmediate(copy);
  EditorSceneManager.SaveScene(scene,path);Build();
 }
 const string path="Assets/Scenes/Student.unity";
 [MenuItem("Practice/Verify Student and build Windows")]
 public static void Build(){
  var scene=EditorSceneManager.OpenScene(path);
  EditorSceneManager.SaveScene(scene,path);
  EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
  EditorSceneManager.OpenScene(path);
  var g=GameObject.Find("GameManager").GetComponent<GameManager>();
  if(g.variantNumber!=10||g.items.Length!=6||!g.player||!g.hud)throw new System.Exception("Student links");
  for(int i=0;i<6;i++)if(g.items[i].index!=i)throw new System.Exception("Index");
  if(EditorApplication.isPlaying)throw new System.Exception("Play");
  foreach(string n in new[]{"Player","Item","Hazard","Button"}){
    var obj=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+n+".prefab");
    Debug.Log("PREFAB "+n+".prefab components="+obj.GetComponentsInChildren<Component>(true).Length);
  }
  Debug.Log("SCENE "+g.gameObject.scene.name+" play="+EditorApplication.isPlaying+" player="+g.player.name+" hud="+g.hud.name+" indices="+string.Join(",",System.Array.ConvertAll(g.items,i=>i.index)));
  Debug.Log("REOPEN OK "+path+" variantNumber="+g.variantNumber+" items="+g.items.Length);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=720;
  PlayerSettings.resizableWindow=true;
  AssetDatabase.SaveAssets();
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=new[]{path},locationPathName="Build/Robot.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
  Debug.Log("ROBOT BUILD "+report.summary.result+" errors="+report.summary.totalErrors);
  if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}