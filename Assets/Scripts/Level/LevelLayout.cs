using UnityEngine;
public partial class LumenGame {
 MapDefinition CurrentMap=>MapCatalog.All[Mathf.Clamp(stage-1,0,MapCatalog.All.Length-1)];
 System.Collections.Generic.IEnumerator<object> BuildLayoutSteps(){
  int count=0;
  var map=CurrentMap;
  foreach(var r in map.Floors){Terrain(r.x,r.y,r.width,r.height);if(++count%6==0)yield return null;}
  foreach(var r in map.Ledges){Terrain(r.x,r.y,r.width,r.height);if(++count%6==0)yield return null;}
  foreach(var p in map.Platforms){Moving(p);if(++count%6==0)yield return null;}
  foreach(var p in map.Ladders){Ladder(p.x,1,p.y);if(++count%6==0)yield return null;}
  foreach(var p in map.Enemies){EnemyAt(p);if(++count%6==0)yield return null;}
  foreach(var p in map.Gems){Gem(p);if(++count%6==0)yield return null;}
  foreach(float x in map.Spikes){Hazard(x);if(++count%6==0)yield return null;}
  foreach(var r in map.Floors)for(float x=r.x+1.5f;x<r.xMax-.6f;x+=2.3f){bool blocked=false;foreach(float spike in map.Spikes)if(Mathf.Abs(spike-x)<.8f)blocked=true;if(!blocked){Gem(new Vector2(x,1.65f));if(++count%6==0)yield return null;}}
 }
}
