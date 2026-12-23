using UnityEngine;

public partial class LumenGame {
 enum BossPhase { Rest, Warning, Strike, Recovery }

 static readonly string[] BossNames={"VỆ BINH ĐÁ","MÃNG XÀ DUNG NHAM","PHÁP SƯ BÓNG TỐI"};
 static readonly Color[] BossColors={
  new Color(.60f,.95f,.72f),new Color(1f,.52f,.24f),new Color(.76f,.58f,1f)
 };
 SpriteRenderer stageBoss,bossWarning,bossAttack;
 int bossVariant,bossMaxHp,bossHp;
 float bossTime,bossHitCooldown,bossStartX,bossTargetX,bossDirection;
 bool bossAttacked, bossEngaged;
 BossPhase bossPhase;
 Vector2 bossHome;
 Sprite[] bossSprites=new Sprite[3];

 void BuildStageBoss(){
  stageBoss=bossWarning=bossAttack=null;
  bossHp=bossMaxHp=0;
  bossPhase=BossPhase.Rest;
  bossTime=.9f;
  bossHitCooldown=0;
  bossEngaged=false;
  if(stage%MapCatalog.StagesPerRegion!=0)return;

  bossVariant=(stage-1)/MapCatalog.StagesPerRegion;
  bossMaxHp=bossHp=3+bossVariant;
  bossHome=new Vector2(CurrentMap.Width-3.65f,1.58f);
  if(!bossSprites[bossVariant])bossSprites[bossVariant]=LumenArt.StageBossArt(bossVariant);
  stageBoss=SpriteObj(BossNames[bossVariant],bossSprites[bossVariant],bossHome,7,groups["Enemies"]);
  Trigger(stageBoss.gameObject,new Vector2(1.10f,1.12f),"Boss");

  var glow=LumenSpriteLibrary.Get("Effects/Glow",()=>LumenArt.Glow());
  bossWarning=SpriteObj("Boss warning",glow,bossHome,4,groups["Effects"]);
  bossAttack=SpriteObj("Boss strike",glow,bossHome,8,groups["Effects"]);
  bossWarning.enabled=bossAttack.enabled=false;
 }

 void TickStageBoss(float dt){
  if(!stageBoss||bossHp<=0)return;
  bool nearby=!insideSecretRoom&&body.position.x>=CurrentMap.Width-9f;
  if(!nearby){ResetBossAttack();return;}
  bossEngaged=true;
  bossHitCooldown=Mathf.Max(0,bossHitCooldown-dt);
  bossTime-=dt;
  switch(bossPhase){
   case BossPhase.Rest:
   case BossPhase.Recovery:
    if(bossTime<=0)WarnBossAttack();
    break;
   case BossPhase.Warning:
    bossWarning.color=new Color(1f,.68f,.25f,.68f+.23f*Mathf.Sin(clock*18f));
    if(bossTime<=0){
     bossPhase=BossPhase.Strike;
     bossTime=BossStrikeDuration();
     bossWarning.enabled=false;
     bossAttacked=false;
     PlayEffect("hurt");
    }
    break;
   case BossPhase.Strike:
    AdvanceBossStrike();
    if(bossTime<=0){
     bossAttack.enabled=false;
     bossPhase=BossPhase.Recovery;
     bossTime=bossHp*2<=bossMaxHp?.92f:1.30f;
    }
    break;
  }
  stageBoss.flipX=body.position.x<stageBoss.transform.position.x;
  stageBoss.color=bossHitCooldown>.44f?new Color(1,.54f,.57f):
   bossPhase==BossPhase.Warning?Color.Lerp(Color.white,BossColors[bossVariant],.55f):Color.white;
 }

 void ResetBossAttack(){
  if(!bossEngaged)return;
  bossEngaged=false;
  bossPhase=BossPhase.Rest;
  bossTime=.9f;
  bossAttack.enabled=bossWarning.enabled=false;
  stageBoss.transform.position=bossHome;
 }

 float BossStrikeDuration()=>bossVariant==2?.92f:.48f;

 void WarnBossAttack(){
  bossPhase=BossPhase.Warning;
  bossTime=bossHp*2<=bossMaxHp?.74f:1.02f;
  bossStartX=stageBoss.transform.position.x;
  bossDirection=body.position.x<bossStartX?-1:1;
  bossTargetX=bossVariant==0
   ?Mathf.Clamp(bossStartX+bossDirection*2.6f,CurrentMap.Width-5.25f,CurrentMap.Width-2.25f)
   :Mathf.Clamp(body.position.x,CurrentMap.Width-5.45f,CurrentMap.Width-1f);

  float warningX=bossVariant==1?bossTargetX:bossVariant==0?(bossStartX+bossTargetX)*.5f:bossStartX+bossDirection*1.45f;
  float warningWidth=bossVariant==1?1.55f:bossVariant==0?Mathf.Abs(bossTargetX-bossStartX)+1.05f:3.2f;
  bossWarning.transform.position=new Vector2(warningX,bossVariant==2?1.69f:1.10f);
  bossWarning.transform.localScale=new Vector3(warningWidth,.23f,1);
  bossWarning.enabled=true;
 }

 void AdvanceBossStrike(){
  if(bossVariant==0){
   float progress=1-Mathf.Clamp01(bossTime/BossStrikeDuration());
   stageBoss.transform.position=new Vector2(Mathf.Lerp(bossStartX,bossTargetX,progress),bossHome.y);
   return;
  }

  float elapsed=BossStrikeDuration()-Mathf.Max(0,bossTime);
  bool fissure=bossVariant==1;
  var centerPoint=fissure?new Vector2(bossTargetX,1.61f):
   new Vector2(bossStartX+bossDirection*(.7f+elapsed*6.1f),1.69f);
  var size=fissure?new Vector2(1.45f,1.22f):new Vector2(.66f,.66f);
  bossAttack.transform.position=centerPoint;
  bossAttack.transform.localScale=new Vector3(size.x,size.y,1);
  bossAttack.color=BossColors[bossVariant];
  bossAttack.enabled=true;
  Bounds player=capsule.bounds;
  Vector2 half=size*.5f;
  if(!bossAttacked&&player.max.x>centerPoint.x-half.x&&player.min.x<centerPoint.x+half.x
     &&player.max.y>centerPoint.y-half.y&&player.min.y<centerPoint.y+half.y){
   bossAttacked=true;
   Damage();
  }
 }

 void ContactBoss(Collider2D other){
  if(bossHp<=0||!stageBoss)return;
  if(bossPhase!=BossPhase.Strike&&IsEnemyStomp(other)){
   body.linearVelocity=new Vector2(body.linearVelocity.x,8.4f);
   if(bossHitCooldown>0)return;
   bossHp--;
   bossHitCooldown=.62f;
   SpawnBurst(other.bounds.center,BossColors[bossVariant],14,.38f);
   PlayEffect("gem");
   if(bossHp==0){
    stageBoss.gameObject.SetActive(false);
    bossWarning.enabled=bossAttack.enabled=false;
    score+=120;
    RecordBest();
   }
   SaveProgress();
  }else if(bossHitCooldown<=0){
   Damage();
  }
 }

 void RestoreStageBoss(int health){
  if(!stageBoss)return;
  bossHp=Mathf.Clamp(health,0,bossMaxHp);
  if(bossHp==0)stageBoss.gameObject.SetActive(false);
 }

 void DrawBossStatus(){
  if(!stageBoss||bossHp<=0||insideSecretRoom||!bossEngaged)return;
  Color tint=BossColors[bossVariant];
  Fill(new Rect(402,117,476,44),panel);
  Fill(new Rect(416,147,448,7),new Color(.1f,.12f,.17f));
  Fill(new Rect(416,147,448*(float)bossHp/bossMaxHp,7),tint);
  GUI.Label(new Rect(402,119,476,26),BossNames[bossVariant],center);
 }
}
