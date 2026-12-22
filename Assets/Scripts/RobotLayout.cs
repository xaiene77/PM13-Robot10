using System;
// Один макет в логических пикселях. Координаты предметов заданы сценой.
public abstract class RobotLayout {
 public abstract void Draw(string key,string sprite,string text,int color,float x,float y,float width,float height,int size,int action);
 const int ink=0x081729,light=0xeaf6ff,muted=0x9dbbd6,blue=0x57ccff,amber=0xffbc42,ok=0x60edc5,red=0xff8a70,bar=0x142c46,white=0xffffff;
 int seq;
 public float Scale, W,H;
 void Pic(string name,float x,float y,float w,float h){ Draw("p"+seq++,name,null,white,x-w/2,y-h/2,w,h,0,-1); }
 void Rect(float x,float y,float w,float h,int c){Draw("r"+seq++,null,null,c,x,y,w,h,0,-1);}
 void Text(string t,float x,float y,float width,int z,int col,string key=""){Draw(key==""?"t"+seq++:key,null,t,col,x-width/2,y-z*.85f,width,z*1.7f,z,-1);}
 void Button(int id,string t,float x,float y,float w,float h,int col){
  Draw("b"+id,null,null,col,x-w/2,y-h/2,w,h,0,id);
  if(id>=5)Pic("Arrow"+(id-5),x,y,h*.58f,h*.58f);
  else Text(t,x,y,w,22,col==amber?ink:white);
 }
 public void Paint(int width,int height,RobotRun m,float px,float py,float time,float[] items,float[] hazards,float ex,float ey){
  seq=0;bool tall=height>width;
  Scale=Math.Min(width/(tall?720f:1280f),height/(tall?1280f:720f));W=width/Scale;H=height/Scale;
  float cx=W/2,cy=H/2;
  Rect(0,0,W,H,ink);
  if(m.screen!=1){
   bool menu=m.screen==0,pause=m.screen==2,win=m.screen==3;
   int c=menu?blue:pause?amber:win?ok:red;
   float gap=tall?1.32f:1;
   Pic("Grid",cx,cy,W,H);
   Rect(cx-(tall?340:468),cy-297*gap,tall?680:936,594*gap,ink);
   Rect(cx-41,cy-269*gap,82,5,c);
   Text("ВАРИАНТ  10     /     РОБОТОТЕХНИКА",cx,cy-229*gap,640,18,c);
   Pic(menu||pause?"Bot":win?"Port":"Danger",cx,cy-133*gap,128*gap,128*gap);
   Text(menu?"Команды робота":pause?"Пауза":win?"Победа":"Поражение",cx,cy-24*gap,tall?660:870,tall?54:62,light,menu?"MenuTitle":pause?"PauseTitle":"ResultTitle");
   Text(menu?"Активируйте команды от 1 до 5 по порядку.":pause?"Выполнено "+m.count+"/5. Жизни "+m.lives+".":win?"Все пять команд загружены в терминал.":"Робот потерял все три жизни.",cx,cy+48*gap,660,25,light,menu?"MenuGoal":pause?"PauseInfo":"ResultMessage");
   Text(menu?"Обойдите разряды и войдите в терминал.":pause?"Далее   /   "+m.Next:win?"Осталось жизней   /   "+m.lives:"Выполнено команд   /   "+m.count+" из 5",cx,cy+86*gap,670,23,muted);
   Button(menu?0:pause?2:4,menu?"НАЧАТЬ":pause?"ПРОДОЛЖИТЬ":"ЗАНОВО",cx,cy+165*gap,340,65*gap,amber);
   if(pause)Button(3,"В МЕНЮ",cx,cy+238*gap,340,57*gap,bar);
   else Text("WASD или стрелки      /      Пауза  Esc",cx,cy+240*gap,635,20,muted);
   return;
  }
  float k=tall?40:56, yy=tall?H*.45f:cy-9;
  Pic("Grid",cx,yy,17*k,9*k);
  for(int i=0;i<6;i++){
   float x=cx+k*items[i*2],y=yy-k*items[i*2+1];
   if(i<m.count) continue;
   bool on=i==m.count&&i<5;
   float r=k*(on?1.42f+.06f*(float)Math.Sin(time*4):1.23f);
   Pic(i==5?"Spare":on?"On":"Off",x,y,r,r);
   if(i<5)Text(""+(i+1),x,y,k, (int)(k*.54f),on?ink:muted);
   else Text("№6",x,y+k*.94f,75,16,muted);
  }
  for(int i=0;i<3;i++)Pic("Danger",cx+k*hazards[i*2],yy-k*hazards[i*2+1],k,k);
  Pic("Port",cx+ex*k,yy-ey*k,k*1.25f,k*1.25f);
  Text("ТЕРМИНАЛ",cx+ex*k,yy-(ey+1)*k,150,tall?14:16,m.count==5?ok:muted);
  Pic("Bot",cx+px*k,yy-py*k,k*1.06f,k*1.06f);
  float top=tall?110:52;
  Text("Команды робота",tall?cx:205,top-12,370,tall?40:29,light,"TitleText");
  Text("Выполнено  "+m.count+" / 5",tall?cx:205,top+(tall?51:25),345,tall?27:21,muted,"ProgressText");
  float row=tall?254:53;
  for(int i=0;i<5;i++){
   float x=cx+(i-2)*(tall?92:72),r=tall?82:61;
   Pic(i<m.count?"Done":i==m.count?"On":"Off",x,row,r,r);
   if(i>=m.count)Text(""+(i+1),x,row,r,tall?30:23,i==m.count?ink:muted);
  }
  Text("Жизни  "+m.lives+" / 3",tall?185:W-220,tall?350:40,300,tall?27:23,light,"LivesText");
  Text(m.Next,tall?W-185:W-220,tall?350:75,300,tall?27:22,amber);
  float foot=tall?H-426:H-66;
  float mid=tall?cx:cx-32;
  Text(m.hint,mid,foot,tall?710:650,tall?25:23,m.warning?red:light,"HintText");
  float bx=tall?cx:W-178,by=tall?H-235:H-65,q=tall?111:63;
  for(int i=0;i<4;i++)Button(i+5,"",bx+(i-1.5f)*(q+9),by,q,q,bar);
  Button(1,"ПАУЗА",tall?cx:170,tall?H-93:H-65,tall?320:170,tall?78:62,bar);
 }
}
