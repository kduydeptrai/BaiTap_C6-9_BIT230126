using UnityEngine;
using System;
public static partial class LumenArt{
 static readonly System.Collections.Generic.Dictionary<int, Sprite> heroArt = new();
 public static Sprite PolishedHero(int character,int frame,int pose){
  int key = character * 256 + pose * 16 + frame;
  if (!heroArt.TryGetValue(key,out var sprite) || !sprite) {
   sprite = HeroPose(character,frame,pose);
   heroArt[key] = sprite;
  }
  return sprite;
 }

 public static Sprite HeroPose(int character,int frame,int pose){
  var c=new Canvas(32,40);Color32 ink=Hex("172337"),cloth=Hex(character==0?"B76B35":character==1?"5475A0":character==2?"744C9A":"347B5E"),light=Hex(character==0?"F2B75D":character==1?"A0C6EA":character==2?"C7A3ED":"82D7A4"),shade=Hex(character==0?"774830":character==1?"374968":character==2?"48365E":"245948"),skin=Hex("EAC49D"),white=Hex("F2F0C3"),boot=Hex("4D414A");
  int phase=frame%4;
  float angle=frame*Mathf.PI/6f;
  float stride=Mathf.Sin(angle);
  float lift=Mathf.Max(0,Mathf.Cos(angle));
  float rearLift=Mathf.Max(0,-Mathf.Cos(angle));
  int sway=pose==1?Mathf.RoundToInt(stride*3):pose==4?phase-1:0;
  int bob=pose==1?Mathf.RoundToInt(Mathf.Abs(stride)*2):pose==0?phase%2:0;
  int l=0,r=0;
  if(pose==4){l=Mathf.RoundToInt(Mathf.Max(0,Mathf.Sin(frame*Mathf.PI/4f))*4);r=Mathf.RoundToInt(Mathf.Max(0,-Mathf.Sin(frame*Mathf.PI/4f))*4);}
  if(pose==7||pose==8)bob=-2;
  if(pose==2){l=3;r=1;}if(pose==3){l=0;r=4;}if(pose==5){l=1;r=3;}if(pose==6){l=2;r=2;}
  // Cape, scarf or pack behind the body.
  if(character==2){
   c.Line(10,25+bob,5-sway/2,12+sway,4,ink);
   c.Line(10,23+bob,5-sway/2,14+sway,3,cloth);
   c.Line(7,20+bob,4-sway/2,14+sway,1,shade);
   c.P(5-sway/2,15+sway,light);
  }
  if(character==3){c.Line(12,26+bob,3,24+sway,2,ink);c.Line(12,26+bob,4,24+sway,1,light);}
  void Leg(int hip, int shift, int lift, bool front) {
   int foot = hip + shift, footY = 5 + lift;
   c.Line(hip,16+bob,(hip+foot)/2,11+lift,3,ink);
   c.Line((hip+foot)/2,11+lift,foot,footY,2,ink);
   c.Line(hip,15+bob,(hip+foot)/2,11+lift,2,front?cloth:shade);
   c.Line((hip+foot)/2,11+lift,foot,footY,1,shade);
   c.E(foot+1,footY,4,2,ink);
   c.R(foot-1,footY,5,2,boot);
   if(front)c.P(foot+3,footY+1,light);
  }
  int step=pose==1?Mathf.RoundToInt(stride*5):pose==7?2:pose==8?3:0;
  Leg(13,-step,pose==1?Mathf.RoundToInt(rearLift*4):Mathf.Max(0,l),false);
  Leg(19,step,pose==1?Mathf.RoundToInt(lift*4):Mathf.Max(0,r),true);
  c.E(16,21+bob,9,9,ink);c.R(9,13+bob,14,15,cloth);c.R(11,15+bob,10,9,light);c.R(9,14+bob,14,3,shade);c.R(15,14+bob,4,3,ink);c.R(16,15+bob,2,1,white);
  if(character==1){c.E(8,23+bob,5,5,ink);c.E(8,23+bob,4,4,cloth);c.E(8,24+bob,2,2,light);c.R(19,17+bob,6,10,shade);}
  else{c.R(5,15+bob,5,11,ink);c.R(6,16+bob,3,9,shade);}
  int armY=pose==4?26+Mathf.RoundToInt(Mathf.Sin(frame*Mathf.PI/4f)*4):pose==6?23:pose==3?27:pose==1?19-Mathf.RoundToInt(stride*3):19+bob;
  int handX=pose==1?26-Mathf.RoundToInt(stride*3):pose==7?27:26;
  c.Line(22,23+bob,handX,armY,3,ink);
  c.Line(22,23+bob,handX,armY,2,cloth);
  c.E(handX,armY,2,2,skin);
  if(character==1){c.E(25,18,6,8,ink);c.E(25,18,5,7,cloth);c.E(25,18,2,3,light);c.P(25,23,white);}
  if(character==2){c.Line(27,8,27,32,1,ink);c.Line(27,10,27,31,1,shade);c.E(27,34,3,4,light);c.P(27,36,white);}
  c.E(16,32+bob,10,7,ink);c.E(15,32+bob,9,6,cloth);c.E(14,34+bob,7,4,light);
  if(character==2){c.E(14,34+bob,8,5,light);c.R(9,28+bob,13,7,shade);c.R(15,29+bob,10,6,ink);c.R(17,30+bob,7,4,skin);c.R(20,32+bob,2,2,ink);}
  else{c.R(13,27+bob,13,8,ink);c.R(14,28+bob,11,6,Hex("24576C"));c.R(15,32+bob,8,1,Hex("9FE8E3"));c.R(22,29+bob,2,2,Hex("C6FFF3"));c.P(14,36+bob,white);}
  if(character==1){c.R(7,32+bob,3,6,shade);c.R(23,34+bob,4,3,light);}
  if(character==3){c.R(8,28+bob,7,3,shade);c.R(9,28+bob,6,1,light);}
  c.Line(10,23+bob,12,27+bob,1,light);
  c.R(13,14+bob,6,1,Color32.Lerp(shade,light,.55f));
  c.P(16,15+bob,white);
  if(pose==5){c.R(2,17,5,1,light);c.R(0,22,8,1,Color32.Lerp(light,white,.5f));}
  return c.End(32);
 }
 public static Sprite Hero(int frame,bool air)=>HeroPose(0,frame,air?2:1);
}

