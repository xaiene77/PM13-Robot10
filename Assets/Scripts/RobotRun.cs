using System;
public class RobotRun {
 public int count, lives, screen, sound=-1;
 public float shield;
 public bool warning;
 public string hint;
 public int target=5;
 public RobotRun(){ Reset(0); }
 public void Reset(int page) {
  count=0;lives=3;shield=0;screen=page;warning=false;sound=-1;
  hint="Начните с команды №1. Обходите разряды.";
 }
 public string Next {get{return count<target?"Команда №"+(count+1):"Терминал";}}
 public void Say(string msg,int tone){hint=msg;sound=tone;warning=tone==1||tone==4;}
 public bool Take(int index){
  if(screen!=1 || index<count)return false;
  if(index>=target){Say("№"+(index+1)+" вне программы. "+(count==target?"Войдите в терминал.":"Нужна команда №"+(count+1)+"."),1);return false;}
  if(index!=count){Say("Рано для №"+(index+1)+". Сначала нужна команда №"+(count+1)+".",1);return false;}
  count++;
  Say("Команда №"+count+" принята. "+(count==target?"Войдите в терминал.":"Далее №"+(count+1)+"."),0);
  return true;
 }
 public void Exit(){
  if(screen!=1)return;
  if(count<target)Say("Терминал закрыт. Нужна команда №"+(count+1)+".",1);
  else {screen=3;Say("Программа загружена в терминал.",2);}
 }
 public bool Hit(float time){
  if(screen!=1||time<shield)return false;
  shield=time+1;lives--;
  Say("Разряд! Потеряна жизнь. Осталось "+lives+".",lives>0?4:3);
  if(lives==0)screen=4;
  return true;
 }
 public void Pause(){if(screen==1)screen=2;else if(screen==2)screen=1;}
}
