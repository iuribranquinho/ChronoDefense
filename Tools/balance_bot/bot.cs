using System; using System.Collections.Generic; using System.Diagnostics; using ChronoDefense.Data; using ChronoDefense.Editor; using ChronoDefense.Systems; using Unity.Mathematics; using UnityEngine;
// Robô de balanceamento: joga cada fase na simulação real com uma estratégia de jogador mediano.
static class Bot {
 static CampaignSO C;
 static readonly int[] BuildOrder = { 0, 1, 0, 2, 3, 1, 0, 2, 1, 3, 0, 2 };   // Atirador, Lançador, Alquimista, Guarda
 public static int MaxTowers = 12; public static bool Verbose=false; public static Dictionary<string,int> LeakBy=new Dictionary<string,int>();
 public static float SkillUse = 1f;
 static LevelDataSO LevelAt(int L){ var e=C.Eras[BalanceFormulas.EraOf(L)-1]; return e==null?null:e.Levels[BalanceFormulas.LevelInEra(L)-1]; }
 public static int ForceHero=0;
 static HeroDataSO HeroFor(int L){ if(ForceHero>0) return C.Heroes[ForceHero-1]; HeroDataSO best=null; foreach(var h in C.Heroes) if(h!=null && h.UnlockLevel<L && h.AttackDamage>0f && (best==null||h.UnlockLevel>best.UnlockLevel)) best=h; return best; }   // herói de suporte puro (Bapu) não é a escolha de quem joga sozinho
 static List<Vector3> Spots(LevelLayoutSO lay, bool fly){
  var pts=new List<Vector3>(); var path=lay.PathPolyline;
  if(false){ Vector3 a=lay.LairPosition, b2=lay.CorePosition; int n2=(int)Vector3.Distance(a,b2); for(int k=0;k<n2;k++){ float f=k/(float)n2; var q=Vector3.Lerp(a,b2,f); int w=f>0.55f&&f<0.85f?5:2; for(int rr=0;rr<w;rr++) pts.Add(q); } } for(int i=0;i+1<path.Length;i++){ float len=Vector3.Distance(path[i],path[i+1]); int n=Math.Max(1,(int)len); for(int k=0;k<n;k++) pts.Add(Vector3.Lerp(path[i],path[i+1],k/(float)n)); }
  var b=new Bounds(path[0],Vector3.zero); foreach(var p in path) b.Encapsulate(p);
  var cand=new List<(Vector3 p,int s)>();
  for(float x=b.min.x-10;x<=b.max.x+10;x+=1.5f) for(float z=b.min.z-10;z<=b.max.z+10;z+=1.5f){ var c=new Vector3(x,0,z); int s=0; foreach(var q in pts){ float dx=q.x-x,dz=q.z-z; if(dx*dx+dz*dz<7.0f*7.0f) s++; } if(s>0) cand.Add((c,s)); }
  cand.Sort((a,bb)=>bb.s.CompareTo(a.s)); var r=new List<Vector3>(); foreach(var c in cand) r.Add(c.p); return r; }
 public struct Result { public bool Won; public int Lives, Start, Wave, Waves; public float Secs; }
 public static Result Play(int L, int hardSeed=12345){
  var lv=LevelAt(L); var hero=HeroFor(L);
  var sim=new CombatSimulation(); var dv=System.Environment.GetEnvironmentVariable("DIFF"); if(dv!=null) sim.Rules=MatchRules.For((Difficulty)int.Parse(dv), GameMode.Standard);   // DIFF=0 Fácil, 1 Médio, 2 Difícil
  sim.Load(lv,C.Towers, hero!=null? new[]{hero} : new HeroDataSO[0], 0, (uint)hardSeed);
  int built=0; var slots=new List<int>(); int heroPlaced=0;
  // leitura da fase, como um jogador: voadores, camuflados, blindados
  bool fly=false, camo=false; int armored=0, total=0;
  foreach(var e in EnemyCatalog.Collect(lv)){ if(e==null) continue; total++; if(e.HasTrait(EnemyTraits.Flying)) fly=true; if(e.HasTrait(EnemyTraits.Camo)) camo=true; if(e.Armor>=40f||e.HasTrait(EnemyTraits.Shield)) armored++; }
  int armSp=0, allSp0=0; foreach(var wv in lv.Waves) foreach(var g in wv.Groups){ allSp0+=g.Count; if(g.Enemy!=null&&(g.Enemy.Armor>=40f||g.Enemy.HasTrait(EnemyTraits.Shield))) armSp+=g.Count; }
  armored = armSp*3>=allSp0 ? total : 0;
  int[] order = fly ? new[]{0,2,0,1,2,0,2,0,3,2,0,2} : armored*3>=total ? new[]{0,2,1,2,3,0,2,1,2,0,2,3} : BuildOrder;
  int camoSpawns=0, allSpawns=0;  foreach(var wv in lv.Waves) foreach(var g in wv.Groups){ allSpawns+=g.Count; if(g.Enemy!=null&&g.Enemy.HasTrait(EnemyTraits.Camo)) camoSpawns+=g.Count; }
  int camoWanted = !camo ? 0 : Math.Min(4, 1 + (camoSpawns*8)/Math.Max(1,allSpawns)); var camoSlots=new List<int>(); if(lv.Boss!=null){ bool bc=lv.Boss.HasTrait(EnemyTraits.Camo); if(lv.Boss.Phases!=null) foreach(var ph in lv.Boss.Phases) if(ph.SummonType!=null&&ph.SummonType.HasTrait(EnemyTraits.Camo)) bc=true; if(bc){ camo=true; camoWanted=Math.Max(camoWanted,3);} } if(camoWanted>=3) order=new[]{0,2,0,1,0,2,3,0,2,1,0,2}; var spots=Spots(lv.Layout, fly);
  long steps=0; var sw=Stopwatch.StartNew(); float decide=0;
  while(sim.Phase!=SimPhase.Won && sim.Phase!=SimPhase.Lost && steps<30L*60*60*3){
   decide-=1f/30f;
   if(decide<=0){ decide=0.5f;
    // herói
    if(heroPlaced==0 && hero!=null && built>=2 && sim.HeroesAllowed(false) && sim.Gold>=sim.HeroCost(0)){
      foreach(var p in spots){ int sp=sim.AcquireSpot(p); if(sp<0) continue; if(sim.SummonHero(0,sp)>=0){ heroPlaced=1; } break; } }
    // gastar: construir até o limite, senão a melhoria mais barata
    for(int guard=0;guard<6;guard++){
     int bestSlot=-1,bestPath=-1,bestCost=int.MaxValue;
     foreach(int s in slots) for(int pth=0;pth<3;pth++){ if(sim.IsPathLocked(s,pth)) continue; int c=sim.UpgradeCost(s,pth); int pref = pth==(s%2)?0: pth==2?2:1; int cc=c+pref*c/2; if(camoSlots.Contains(s)) cc/=3; if(cc<bestCost){bestCost=cc;bestSlot=s;bestPath=pth;} }
     int want=order[built%order.Length]; while(!sim.IsArchetypeAllowed(sim.TowerDefs[want])) want=(want+1)%4;
     bool saveForHero = heroPlaced==0 && hero!=null && built>=2 && sim.HeroesAllowed(false);
     if(saveForHero) break;
     bool buildFirst = built<MaxTowers && (built<3 || slots.Count==0 || sim.TowerCost(want) <= bestCost*1.2f || built<2+ (sim.WaveNumber/3));
     if(buildFirst && sim.Gold>=sim.TowerCost(want)){
       bool ok=false; foreach(var p in spots){ int sp=sim.AcquireSpot(p); if(sp<0) continue; int slot=sim.BuildTower(sp,want); if(slot>=0){ slots.Add(slot); built++; ok=true; } break; }
       if(!ok) { built=MaxTowers; } continue; }
     // camuflados: um Atirador vai até o Batedor nível 2 (path 3, nível 2) antes de qualquer outra melhoria
     if(camo){ if(camoSlots.Count<camoWanted) foreach(int s in slots) if(!camoSlots.Contains(s) && sim.TowerDefs[sim.Units[s].DefIndex].Archetype==TowerArchetype.Marksman){camoSlots.Add(s); if(camoSlots.Count>=camoWanted) break;}
       bool waiting=false; foreach(int cs in camoSlots) if(sim.Upgrades[cs].Get(2)<2 && !sim.IsPathLocked(cs,2)){ if(sim.Upgrade(cs,2)) { waiting=false; goto spent; } waiting=true; break; }
       if(waiting) break; }
     if(bestSlot>=0 && sim.Upgrade(bestSlot,bestPath)) continue;
     break;
     spent: ; }
    // habilidade
    if(SkillUse>0 && sim.CanCastHeroSkill(0)){ int lead=-1; float lp=float.MaxValue; for(int i=0;i<sim.Creeps.Capacity;i++){ if(sim.Creeps.Active[i]==0) continue; var c=sim.Creeps.Items[i]; if((c.Flags&CreepFlags.Alive)==0) continue; if(c.Progress<lp){lp=c.Progress;lead=i;} } if(lead>=0) sim.CastHeroSkill(0,sim.Creeps.Items[lead].Pos); }
    if(sim.Phase==SimPhase.Building||sim.Phase==SimPhase.Intermission){ if(Verbose){ string tw=""; foreach(int s2 in slots) tw+=sim.TowerDefs[sim.Units[s2].DefIndex].Archetype.ToString()[0]+""+sim.Upgrades[s2].Get(0)+sim.Upgrades[s2].Get(1)+sim.Upgrades[s2].Get(2)+" "; Console.WriteLine($"  onda {sim.WaveNumber+1}: ouro {sim.Gold} vidas {sim.Lives} heroi {heroPlaced} torres {tw}"); } sim.StartNextWave(false); }
   }
   sim.Step(); steps++;
   if(Verbose && sim.WaveNumber==sim.WaveCount && steps%300==0){ var fc=typeof(CombatSimulation).GetField("_cursor",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance); var ft=typeof(CombatSimulation).GetField("_waveTime",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance); Console.Write($"cursor {fc.GetValue(sim)} wt {ft.GetValue(sim)} "); string bh=""; for(int bi=0;bi<sim.Creeps.Capacity;bi++){ if(sim.Creeps.Active[bi]!=0&&sim.Creeps.Items[bi].IsBoss!=0) bh=$" chefe {sim.Creeps.Items[bi].Hp:0}/{sim.Creeps.Items[bi].MaxHp:0} escudo {sim.Creeps.Items[bi].Shield:0} prog {sim.Creeps.Items[bi].Progress:0}"; } Console.WriteLine($"   t={steps/30}s vivos {sim.Creeps.ActiveCount} vidas {sim.Lives} perdidas {sim.LivesLost}"+bh); }
   for(int ei=0;ei<sim.Events.Count;ei++){ var ev=sim.Events[ei]; if(Verbose && ev.Type==GameEventType.Leak && sim.WaveNumber==sim.WaveCount && steps>20000 && steps<26000) Console.WriteLine($"    vazou {sim.EnemyTypes[ev.B].name} em t={steps/30}s"); if(ev.Type==GameEventType.Leak){ string n=sim.EnemyTypes[ev.B].name; if(System.Environment.GetEnvironmentVariable("WAVES")!=null) n+="@"+sim.WaveNumber; LeakBy.TryGetValue(n,out int v); LeakBy[n]=v+(int)ev.Value; } } sim.Events.Clear();
  }
  if(Verbose) for(int i=0;i<sim.Creeps.Capacity;i++){ if(sim.Creeps.Active[i]==0) continue; var c=sim.Creeps.Items[i]; Console.WriteLine($"   preso: {sim.EnemyTypes[c.TypeIndex].name} hp {c.Hp:0}/{c.MaxHp:0} escudo {c.Shield:0} bloq {c.Blocked} atord {c.StunTimer:0.0} pos {c.Pos} flags {c.Flags} dps {sim.CreepMeleeDps(c):0.0}"); }
  if(Verbose) Console.WriteLine($"  fim: fase {sim.Phase} passos {steps} vivos {sim.Creeps.ActiveCount} vidas {sim.Lives} perdidas {sim.LivesLost}");
  var r=new Result{Won=sim.Phase==SimPhase.Won,Lives=sim.Lives,Start=sim.StartLives,Wave=sim.WaveNumber,Waves=sim.WaveCount,Secs=(float)sw.Elapsed.TotalSeconds};
  sim.Dispose(); return r; }
 static void Main(string[] a){
  MvpDataGenerator.Generate();
  C=UnityEditor.AssetDatabase.LoadAssetAtPath<CampaignSO>("Assets/_ChronoDefense/Data/Campaign.asset");
  if(C==null){ Console.WriteLine("campanha não gerada"); return; }
  Verbose=a.Length>3 && a[3]=="v"; if(System.Environment.GetEnvironmentVariable("HERO")!=null) ForceHero=int.Parse(System.Environment.GetEnvironmentVariable("HERO"));
  if(System.Environment.GetEnvironmentVariable("COUNT")!=null){ var sp=new Dictionary<string,int>(); var lvls=new Dictionary<string,int>(); var first=new Dictionary<string,int>();
   for(int L=1;L<=500;L++){ var lv=LevelAt(L); if(lv==null) continue; var seen=new HashSet<string>(); foreach(var wv in lv.Waves) foreach(var g in wv.Groups){ if(g.Enemy==null) continue; string n=g.Enemy.name; sp[n]=(sp.ContainsKey(n)?sp[n]:0)+g.Count; if(seen.Add(n)){ lvls[n]=(lvls.ContainsKey(n)?lvls[n]:0)+1; if(!first.ContainsKey(n)) first[n]=L; } } }
   foreach(var kv in sp) Console.WriteLine($"{kv.Key}\t{kv.Value}\t{lvls[kv.Key]}\t{first[kv.Key]}"); return; }
  int from=a.Length>0?int.Parse(a[0]):1, to=a.Length>1?int.Parse(a[1]):200, step=a.Length>2?int.Parse(a[2]):1;
  for(int L=from;L<=to;L+=step){ if(LevelAt(L)==null) continue; LeakBy.Clear(); var r=Play(L); string lk=""; foreach(var kv in LeakBy) lk+=kv.Key.Replace("CRP_E1_","").Replace("CRP_E2_","")+":"+kv.Value+" "; Console.WriteLine($"L{L,3} {(r.Won?"VENCEU":"perdeu")} vidas {r.Lives,2}/{r.Start} onda {r.Wave}/{r.Waves}  ({r.Secs:0.0}s)  vazou: {lk}"); }
 }
}
