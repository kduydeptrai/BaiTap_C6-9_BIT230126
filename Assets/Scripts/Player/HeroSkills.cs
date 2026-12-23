using UnityEngine;
public partial class LumenGame {
 int heroIndex; float skillCooldown,skillTime;bool shielded;int facing=1;bool skillPressed;
 HeroDefinition SelectedHero=>HeroCatalog.All[Mathf.Clamp(heroIndex,0,HeroCatalog.All.Length-1)];
 Sprite[] heroIdle=new Sprite[2],heroClimb=new Sprite[8];Sprite heroFall,heroSkill,heroHurt,heroLand,heroBrake;
 void LoadHeroSprites(){
  int character=heroIndex;
  for(int i=0;i<heroFrames.Length;i++)heroFrames[i]=LumenArt.PolishedHero(character,i,1);
  for(int i=0;i<heroClimb.Length;i++)heroClimb[i]=LumenArt.PolishedHero(character,i,4);
  for(int i=0;i<heroIdle.Length;i++)heroIdle[i]=LumenArt.PolishedHero(character,i,0);
  heroAir=LumenArt.PolishedHero(character,0,2);
  heroFall=LumenArt.PolishedHero(character,0,3);
  heroSkill=LumenArt.PolishedHero(character,0,5);
  heroHurt=LumenArt.PolishedHero(character,0,6);
  heroLand=LumenArt.PolishedHero(character,0,7);
  heroBrake=LumenArt.PolishedHero(character,0,8);
 }
 void ResetSkill(){skillCooldown=skillTime=0;shielded=false;skillPressed=false;facing=1;}
 void TickSkill(float dt){skillCooldown=Mathf.Max(0,skillCooldown-dt);skillTime=Mathf.Max(0,skillTime-dt);if(skillTime<=0)shielded=false;if(inputX!=0)facing=inputX>0?1:-1;if(Input.GetKeyDown(KeyCode.E)||skillPressed){skillPressed=false;ActivateSkill();}}
 void ActivateSkill(){if(skillCooldown>0||!body||onLadder)return;if((heroIndex==2||heroIndex==3)&&grounded)return;skillCooldown=SelectedHero.Cooldown;
  switch(heroIndex){case 0:skillTime=.24f;body.linearVelocity=new Vector2(facing*12.5f,0);break;case 1:skillTime=4;shielded=true;break;case 2:body.linearVelocity=new Vector2(body.linearVelocity.x,SelectedHero.Jump*1.04f);jumpLock=.13f;skillTime=.35f;break;case 3:skillTime=1.7f;break;}
  SpawnBurst(body.position,SelectedHero.Accent,12,.45f);PlayEffect("skill");
 }
}


