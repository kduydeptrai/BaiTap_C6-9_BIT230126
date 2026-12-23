using UnityEngine;
using System;
public static class LumenSpriteLibrary {
 static readonly System.Collections.Generic.Dictionary<string,Sprite> sprites=new();
 public static Sprite Get(string path,Func<Sprite> fallback){
  if(sprites.TryGetValue(path,out var cached)&&cached)return cached;
  var asset=Resources.Load<Sprite>("Lumen/"+path);
  var sprite=asset?asset:fallback();
  if(sprite)sprites[path]=sprite;
  return sprite;
 }
}
