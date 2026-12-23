using UnityEngine;
public static class MovementRules{
 public static float Step(float current,float goal,float acceleration,float dt)=>Mathf.MoveTowards(current,goal,acceleration*dt);
 public static float Gravity(float vy,bool held,bool gliding)=>gliding?.65f:vy<-.1f?3.9f:!held&&vy>0?5.2f:3.0f;
}
public partial class LumenGame {
 bool jumpHeld,wasGrounded;float jumpLock;int climbInput;
 float feetBeforeStep=float.NaN;
 float fallSpeed, landingImpact;
 void ResetMovement(){jumpHeld=wasGrounded=false;jumpLock=0;climbInput=0;feetBeforeStep=float.NaN;fallSpeed=landingImpact=0;ResetTouchControls();}
 void FixedUpdate(){
  if(IsTransitioning||loadingPresentation||!started||paused||won||lost||!body||!body.simulated)return;
  float dt=Time.fixedDeltaTime;jumpLock=Mathf.Max(0,jumpLock-dt);
  var bounds=capsule.bounds;var foot=new Vector2(bounds.center.x,bounds.min.y+.075f);
  feetBeforeStep=bounds.min.y;
  var cast=Physics2D.BoxCast(foot,new Vector2(bounds.size.x*.78f,.06f),0,Vector2.down,.095f,1<<GroundLayer);
  grounded=activeLadder<0&&jumpLock<=0&&body.linearVelocity.y<=.7f&&cast.collider!=null&&cast.normal.y>.6f&&cast.point.y<=bounds.min.y+.035f;
  if(grounded){
   if(!wasGrounded&&fallSpeed>2.5f){
    landingImpact=Mathf.Clamp01(fallSpeed/12f);
    SpawnBurst(foot,new Color(.78f,.88f,.74f),Mathf.RoundToInt(4+landingImpact*6),.24f);
   }
   fallSpeed=0;
  }else if(activeLadder<0){
   fallSpeed=Mathf.Max(fallSpeed,-body.linearVelocity.y);
  }else{
   fallSpeed=0;
  }
  wasGrounded=grounded;coyote=grounded?.14f:Mathf.Max(0,coyote-dt);
  UpdateMovingPlatforms(cast);UpdateEnemyPatrols();
  if(MoveOnLadder(climbInput))return;
  float goal=inputX*SelectedHero.Speed;
  float vx=MovementRules.Step(body.linearVelocity.x,goal,grounded?(Mathf.Abs(inputX)>.01f?48f:72f):30f,dt),vy=body.linearVelocity.y;
  body.gravityScale=MovementRules.Gravity(vy,jumpHeld||(heroIndex==2&&skillTime>0),heroIndex==3&&skillTime>0&&!grounded);
  if(jumpBuffer>0&&coyote>0){vy=SelectedHero.Jump;PlayEffect("jump");SpawnBurst(foot,new Color(.7f,1,.85f),5,.23f);jumpBuffer=coyote=0;jumpLock=.11f;grounded=false;}
  if(heroIndex==0&&skillTime>0){
   // Dash is stopped by a real solid wall, not teleported through it.
   var wall=Physics2D.BoxCast(bounds.center,new Vector2(bounds.size.x*.81f,bounds.size.y*.74f),0,new Vector2(facing,0),12.5f*dt+.055f,1<<GroundLayer);
   if(wall.collider&&Mathf.Abs(wall.normal.x)>.5f){skillTime=0;vx=0;SpawnBurst(body.position,SelectedHero.Accent,7,.28f);}
   else{vx=facing*12.5f;vy=0;body.gravityScale=0;}
  }
  if(heroIndex==3&&skillTime>0&&!grounded){body.gravityScale=.65f;vy=Mathf.Max(vy,-2.4f);}
  body.linearVelocity=new Vector2(vx,Mathf.Max(-18,vy));if(body.position.x<.3f||body.position.x>CurrentMap.Width-.3f)body.position=new Vector2(Mathf.Clamp(body.position.x,.3f,CurrentMap.Width-.3f),body.position.y);
 }
}


