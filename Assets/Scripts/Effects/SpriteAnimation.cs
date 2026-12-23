using UnityEngine;

public partial class LumenGame {
 float runCycle, climbCycle, landingTime;
 bool animatedGrounded;
 const float ArtworkFootY=-.53f;

 void ResetCharacterPose(){
  runCycle=climbCycle=landingTime=0;
  animatedGrounded=false;
  heroSR.transform.localPosition=new Vector3(0,-.06f,0);
  heroSR.transform.localRotation=Quaternion.identity;
  heroSR.transform.localScale=Vector3.one;
 }


void AnimateFrame()
{
    AnimateCharacterPose(Time.deltaTime);

    // Animation Crystal
    foreach (var it in items)
    {
        if (it.go == null || !it.go.activeSelf)
            continue;

        // Chi su dung animation cu
        // neu Crystal khong co Animator
        if (it.animator == null)
        {
            it.go.transform.position =
                it.origin +
                Vector2.up *
                Mathf.Sin(clock * 3 + it.origin.x)
                * 0.075f;
        }

        // Hieu ung long lanh
        if (it.sr != null && it.cycleSprites)
        {
            it.sr.sprite =
                gems[(int)(clock * 5) % 2];
        }
    }

    // Animation quai vat
    foreach (var e in enemies)
    {
        if (e.body.gameObject.activeSelf)
        {
            e.sr.sprite =
                slimes[(int)(clock * 7) % 2];
        }
    }
}


 void AnimateCharacterPose(float dt){
  Vector2 velocity=body.linearVelocity;
  float speed=Mathf.Abs(velocity.x);
  float pace=Mathf.Clamp01(speed/SelectedHero.Speed);
  bool running=grounded&&speed>.35f;
  bool braking=running&&speed>1.4f&&Mathf.Abs(inputX)>.1f&&velocity.x*inputX<0;
  if(grounded&&!animatedGrounded&&landingImpact>.3f)landingTime=.13f;
  animatedGrounded=grounded;
  if(!grounded||onLadder)landingTime=0;
  bool landing=landingTime>0;
  landingTime=Mathf.Max(0,landingTime-dt);

  if(running)runCycle=Mathf.Repeat(runCycle+dt*Mathf.Lerp(1.1f,2.25f,pace),1f);
  else runCycle=0;
  climbCycle=onLadder
   ?Mathf.Repeat(climbCycle+dt*Mathf.Abs(climbInput)*1.5f,1f)
   :0;

  if(iframes>1.2f)heroSR.sprite=heroHurt;
  else if(onLadder)heroSR.sprite=heroClimb[(int)(climbCycle*heroClimb.Length)];
  else if(skillTime>0&&!shielded)heroSR.sprite=heroSkill;
  else if(!grounded)heroSR.sprite=velocity.y>0?heroAir:heroFall;
  else if(landing)heroSR.sprite=heroLand;
  else if(braking)heroSR.sprite=heroBrake;
  else if(running)heroSR.sprite=heroFrames[(int)(runCycle*heroFrames.Length)];
  else heroSR.sprite=heroIdle[(int)(clock*1.8f)%heroIdle.Length];

  float squash=grounded?landingImpact*.13f:0;
  landingImpact=Mathf.MoveTowards(landingImpact,0,dt*4.5f);
  float stretch=grounded||onLadder?0:Mathf.Clamp01(Mathf.Abs(velocity.y)/14f)*.09f;
  float breath=grounded&&!running?Mathf.Sin(clock*3f)*.022f:0;
  Vector3 scale=new Vector3(1+squash*.7f-stretch*.4f,1-squash+stretch+breath,1);
  float tilt=onLadder?0:braking?Mathf.Sign(velocity.x)*9f:-Mathf.Clamp(velocity.x/SelectedHero.Speed,-1,1)*7f;
  var visual=heroSR.transform;
  float blend=1-Mathf.Exp(-dt*20);
  visual.localScale=Vector3.Lerp(visual.localScale,scale,blend);
  visual.localRotation=Quaternion.Slerp(visual.localRotation,Quaternion.Euler(0,0,tilt),blend);
  Vector3 foot=new Vector3(0,ArtworkFootY,0);
  visual.localPosition=foot-visual.localRotation*Vector3.Scale(foot,visual.localScale)+Vector3.down*.06f;
  heroSR.flipX=braking?velocity.x<0:facing<0;
  heroSR.enabled=iframes==0||(int)(clock*14)%2==0;

if (atlasAnimator != null)
{
    bool useAnimator = grounded
        && !onLadder
        && iframes <= 1.2f
        && !(skillTime > 0 && !shielded)
        && !landing
        && !braking;

    atlasAnimator.Apply(useAnimator, running);
}
 }
}
