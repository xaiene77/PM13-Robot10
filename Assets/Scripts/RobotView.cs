using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public sealed class RobotView : RobotLayout {
 public static int TestWidth, TestHeight;
 GameManager g;
 Dictionary<string,Graphic> store=new Dictionary<string,Graphic>();
 Dictionary<string,Sprite> art=new Dictionary<string,Sprite>();
 float[] items=new float[12], hazards=new float[6];
 Transform exit,root;
 Font font;
 int layer;
 public RobotView(GameManager gm){
  g=gm;root=g.hud.transform;font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
  root.GetComponent<CanvasScaler>().uiScaleMode=CanvasScaler.ScaleMode.ConstantPixelSize;
  foreach(Text t in root.GetComponentsInChildren<Text>(true))if(t.name!="Label")store[t.name]=t;
  string[] names={"PlayButton","PauseButton","ResumeButton","MenuButton","RestartButton","Direction-0","Direction-1","Direction-2","Direction-3"};
  foreach(Button b in root.GetComponentsInChildren<Button>(true)){
   int i=System.Array.IndexOf(names,b.name);if(i<0)continue;
   store["b"+i]=b.GetComponent<Image>(); b.transform.GetChild(0).gameObject.SetActive(false);
   var colors=ColorBlock.defaultColorBlock;colors.highlightedColor=new Color(.9f,.94f,1);colors.pressedColor=new Color(.65f,.73f,.82f);b.colors=colors;
   b.navigation=new Navigation{mode=Navigation.Mode.None};
  }
  foreach(var v in store.Values){v.transform.SetParent(root,false);v.gameObject.SetActive(false);}
  foreach(var block in new[]{g.screens.mainMenuPanel,g.screens.gamePanel,g.screens.pausePanel,g.screens.resultPanel}){
   var image=block.GetComponent<Image>();if(image)image.enabled=false;
   foreach(var pic in block.GetComponentsInChildren<Graphic>(true)) pic.enabled=false;
  }
  for(int i=0;i<6;i++)Pos(items,i,g.items[i].transform);
  for(int i=0;i<3;i++)Pos(hazards,i,GameObject.Find("Hazard-"+(i+1)).transform);
  exit=GameObject.Find("Exit").transform;
  foreach(string n in new[]{"Bot","Danger","On","Off","Done","Spare","Grid","Port","Arrow0","Arrow1","Arrow2","Arrow3"})art[n]=Resources.Load<Sprite>(n);
 }
 void Pos(float[] a,int i,Transform t){a[2*i]=t.position.x;a[2*i+1]=t.position.y;}
 static Color C(int c){return new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);}
 HashSet<Graphic> seen=new HashSet<Graphic>();
 public override void Draw(string key,string sprite,string text,int color,float x,float y,float width,float height,int size,int action){
  Graphic obj;
  if(!store.TryGetValue(key,out obj)){
   var go=new GameObject(key,typeof(RectTransform));go.transform.SetParent(root,false);
   if(text!=null)obj=go.AddComponent<Text>();else obj=go.AddComponent<Image>();
   store.Add(key,obj);
  }
  seen.Add(obj);
  obj.gameObject.SetActive(true);obj.raycastTarget=action>=0;
  if(obj.transform.GetSiblingIndex()!=layer)obj.transform.SetSiblingIndex(layer);layer++;
  var r=obj.rectTransform;r.anchorMax=r.anchorMin=r.pivot=new Vector2(0,1);
  r.anchoredPosition=new Vector2(x*Scale,-y*Scale);r.sizeDelta=new Vector2(width*Scale,height*Scale);
  obj.color=C(color);
  if(obj is Text t){
   t.font=font;t.fontStyle=FontStyle.Bold;t.alignment=TextAnchor.MiddleCenter;t.fontSize=Mathf.RoundToInt(size*Scale);
   t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;t.text=text;
  } else ((Image)obj).sprite=sprite==null?null:art[sprite];
 }
 public void Frame(RobotRun state){
  layer=4;seen.Clear();
  Vector3 xy=g.player.transform.position;
  Paint(TestWidth>0?TestWidth:Screen.width,TestHeight>0?TestHeight:Screen.height,state,xy.x,xy.y,Time.time,items,hazards,exit.position.x,exit.position.y);
  foreach(var obj in store.Values)if(!seen.Contains(obj)&&obj.gameObject.activeSelf)obj.gameObject.SetActive(false);
 }
}