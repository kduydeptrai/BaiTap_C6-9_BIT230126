using UnityEngine;

public static partial class LumenArt {
 public static Sprite StageBossArt(int variant){
  var c=new Canvas(44,40);
  Color32 outline=Hex("161827");
  Color32 dark=Hex(variant==0?"31504F":variant==1?"633046":"382C61");
  Color32 middle=Hex(variant==0?"598479":variant==1?"B45242":"634EA0");
  Color32 light=Hex(variant==0?"A9D6A0":variant==1?"FFD27C":"D6B5FF");
  c.E(22,15,18,13,outline);
  c.E(22,16,16,11,dark);
  c.E(22,19,13,9,middle);
  if(variant==0){
   c.R(5,11,8,18,outline);c.R(6,13,6,14,dark);c.R(7,24,5,3,light);
   c.R(31,11,8,18,outline);c.R(32,13,6,14,dark);c.R(33,24,5,3,light);
   c.R(12,24,20,9,outline);c.R(13,25,18,7,middle);c.R(14,30,16,2,light);
  }else if(variant==1){
   c.Line(15,22,10,34,3,outline);c.Line(15,22,10,34,1,light);
   c.Line(29,22,34,34,3,outline);c.Line(29,22,34,34,1,light);
   c.Line(11,11,5,16,2,middle);c.Line(33,11,38,16,2,middle);
   c.Line(14,14,19,10,1,light);c.Line(24,10,30,14,1,light);
  }else{
   c.E(22,24,12,12,outline);c.E(22,24,10,10,middle);
   c.Line(14,29,22,36,2,light);c.Line(22,36,30,29,2,dark);
   c.E(8,20,4,4,light);c.E(36,20,4,4,light);
  }
  c.R(14,19,16,7,outline);
  c.R(16,22,4,2,light);c.R(24,22,4,2,light);
  c.P(17,23,Hex("FFF4DB"));c.P(25,23,Hex("FFF4DB"));
  c.Line(17,13,22,10,1,light);c.Line(22,10,27,13,1,light);
  return c.End(32);
 }
}
