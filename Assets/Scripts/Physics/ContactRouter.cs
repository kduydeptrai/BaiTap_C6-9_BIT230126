using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 bool IsEnemyStomp(Collider2D enemy){
  if(onLadder||body.linearVelocity.y>=-.4f||float.IsNaN(feetBeforeStep))return false;
  Bounds playerBounds=capsule.bounds, enemyBounds=enemy.bounds;
  float overlap=Mathf.Min(playerBounds.max.x,enemyBounds.max.x)-Mathf.Max(playerBounds.min.x,enemyBounds.min.x);
  return overlap>.06f&&feetBeforeStep>=enemyBounds.max.y-.04f
   &&playerBounds.min.y<=enemyBounds.max.y+.015f&&playerBounds.center.y>enemyBounds.max.y;
 }
 public void Contact(Collider2D other){if(!started||paused||lost||won)return;var m=other.GetComponent<LumenMarker>();if(!m)return;switch(m.kind){case "SecretEnter":QueueSecretTravel(true);break;case "SecretExit":QueueSecretTravel(false);break;case "SecretGem":case "Gem":if(other.gameObject.activeSelf){other.gameObject.SetActive(false);score+=m.kind=="SecretGem"?25:10;SpawnBurst(other.transform.position,new Color(.55f,1,.8f),9,.4f);RecordBest();PlayEffect("gem");SaveProgress();}break;case "Checkpoint":if(!checkpointSet){checkpointSet=true;spawn=new Vector2(CurrentMap.Checkpoint+.25f,1.7f);checkpoint.sprite=LumenSpriteLibrary.Get("World/Checkpoint_Active",()=>LumenArt.Sign(true));PlayEffect("checkpoint");SaveProgress();}break;case "Exit":if(bossHp<=0)advancePending=true;break;case "Boss":ContactBoss(other);break;case "Enemy":if(IsEnemyStomp(other)){other.gameObject.SetActive(false);body.linearVelocity=new Vector2(body.linearVelocity.x,7.5f);score+=15;SpawnBurst(other.transform.position,new Color(.8f,.5f,1),10,.4f);RecordBest();PlayEffect("gem");SaveProgress();}else Damage();break;case "Hazard":Damage();break;}}

}




