using UnityEngine;

public partial class LumenGame {
 const float ChamberFloorTop = -11f;
 const float ChamberWidth = 8f;
 bool insideSecretRoom;
 int pendingSecretTravel;
 float chamberCenter;
 float gateCooldownUntil;
 Vector2 chamberArrival;
 Vector2 trailArrival;
 Vector2 secretEntrance;
 string secretNotice;
 float secretNoticeUntil;

 void ResetSecretRoom(){
  insideSecretRoom=false;
  pendingSecretTravel=0;
  gateCooldownUntil=0;
  secretNoticeUntil=0;
  secretEntrance=Vector2.zero;
 }

 void BuildSecretRoom(){
  // The first extension ledge starts at the checkpoint and already has a ladder.
  Rect ledge=default;
  foreach(var candidate in CurrentMap.Ledges){
   if(Mathf.Abs(candidate.xMin-CurrentMap.Checkpoint)>.01f)continue;
   ledge=candidate;
   break;
  }
  if(ledge.width<3.5f)return;

  const float standingHeight=.60f;
  secretEntrance=new Vector2(ledge.xMax-.55f,ledge.yMax+.70f);
  trailArrival=new Vector2(ledge.xMin+1.75f,ledge.yMax+standingHeight);
  chamberCenter=CurrentMap.Checkpoint+3f;
  float left=chamberCenter-ChamberWidth/2;
  chamberArrival=new Vector2(left+2.15f,ChamberFloorTop+standingHeight);
  var decorations=groups["Decorations"];
  var stone=ground[7];
  var glow=LumenSpriteLibrary.Get("Effects/Glow",()=>LumenArt.Glow());

  var backdrop=SpriteObj("Secret chamber stone backdrop",stone,new Vector2(chamberCenter,ChamberFloorTop+1.9f),-3,decorations);
  backdrop.transform.localScale=new Vector3(ChamberWidth,4f,1);
  backdrop.color=new Color(.18f,.17f,.28f);
  Terrain(left-.4f,ChamberFloorTop-.65f,ChamberWidth+.8f,.65f);
  Terrain(left-.4f,ChamberFloorTop,.4f,3.9f);
  Terrain(left+ChamberWidth,ChamberFloorTop,.4f,3.9f);
  Terrain(left-.4f,ChamberFloorTop+3.9f,ChamberWidth+.8f,.5f);

  for(int i=0;i<3;i++){
   Vector2 position=new Vector2(left+3.85f+i*1.35f,ChamberFloorTop+.75f);
   Gem(position,true);
   var light=SpriteObj("Secret crystal glimmer",glow,position,3,decorations);
   light.color=new Color(.76f,.44f,1f,.45f);
   light.transform.localScale=Vector3.one*.95f;
   RegisterGlow(light,i*1.1f);
  }

  var seal=SpriteObj("Cracked secret entrance",stone,secretEntrance,4,decorations);
  seal.transform.localScale=new Vector3(.75f,1.35f,1);
  seal.color=new Color(.39f,.27f,.53f);
  var clue=SpriteObj("Violet seam",glow,secretEntrance,5,decorations);
  clue.transform.localScale=new Vector3(.23f,1.12f,1);
  clue.color=new Color(.68f,.42f,1f,.72f);
  RegisterGlow(clue,1.8f);
  Trigger(seal.gameObject,new Vector2(1f,1f),"SecretEnter");

  var portal=LumenSpriteLibrary.Get("World/Portal",()=>LumenArt.Portal());
  var passage=SpriteObj("Secret return gate",portal,new Vector2(left+.8f,ChamberFloorTop+.9f),5,decorations);
  passage.transform.localScale=new Vector3(.64f,.58f,1);
  passage.color=new Color(.74f,.64f,1f);
  Trigger(passage.gameObject,new Vector2(.9f,2.3f),"SecretExit");
 }

 void QueueSecretTravel(bool enter){
  if(IsTransitioning||loadingPresentation||insideSecretRoom==enter||Time.unscaledTime<gateCooldownUntil)return;
  pendingSecretTravel=enter?1:-1;
 }

 void TravelToSecretRoom(bool enter){
  RestoreLadderCollision();
  ResetMovement();
  ResetSkill();
  grounded=false;
  jumpBuffer=coyote=0;
  body.gravityScale=3;
  insideSecretRoom=enter;
  Vector2 arrival=enter?chamberArrival:trailArrival;
  body.position=arrival;
  hero.transform.position=arrival;
  body.linearVelocity=Vector2.zero;
  gateCooldownUntil=Time.unscaledTime+1.2f;
  secretNotice=enter?"ĐÃ TÌM THẤY MẬT THẤT":"ĐÃ TRỞ LẠI ĐƯỜNG CHÍNH";
  secretNoticeUntil=Time.unscaledTime+3.5f;
  PlayEffect("gem");
  SnapCamera();
 }

 void DrawSecretNotice(){
  if(Time.unscaledTime<secretNoticeUntil){
   Fill(new Rect(420,78,440,42),panel);
   GUI.Label(new Rect(420,78,440,42),secretNotice,center);
  }else if(!insideSecretRoom&&secretEntrance.y>0&&hero&&
           Vector2.Distance(hero.transform.position,secretEntrance)<2.25f){
   GUI.Label(new Rect(420,78,440,42),"Có ánh tím sau vách đá…",center);
  }else if(insideSecretRoom){
   GUI.Label(new Rect(420,78,440,42),"MẬT THẤT • Cổng về ở bên trái",center);
  }
 }
}
