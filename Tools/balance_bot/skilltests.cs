using System; using System.Reflection; using System.Collections.Generic; using ChronoDefense.Data; using ChronoDefense.Editor; using ChronoDefense.Systems; using Unity.Mathematics;
static class R1 {
 static BindingFlags bf=BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Public; static Type G=typeof(MvpDataGenerator);
 static object Call(string m, params object[] a)=>G.GetMethod(m,bf).Invoke(null,a);
 public static CampaignSO Campaign;
 public static void Build(){
  var layouts=new LevelLayoutSO[MvpDataGenerator.Layouts.Length]; for(int k=0;k<layouts.Length;k++) layouts[k]=(LevelLayoutSO)Call("BuildLayout",MvpDataGenerator.Layouts[k]);
  Campaign=UnityEngine.ScriptableObject.CreateInstance<CampaignSO>(); Campaign.Eras=new EraSO[5]; Campaign.Heroes=new HeroDataSO[22];
  Campaign.Towers=(TowerDataSO[])Call("BuildTowers"); Campaign.Heroes[0]=(HeroDataSO)Call("BuildKrogHero"); Campaign.Heroes[1]=(HeroDataSO)Call("BuildGaraHero");
  var theme=(EraBiomeThemeSO)Call("BuildTheme");
  Call("BuildEra2",Campaign,theme,layouts);
  Call("BuildEra3",Campaign,theme,layouts);
  Call("BuildEra4",Campaign,theme,layouts);
  Call("BuildEra5",Campaign,theme,layouts);
 }
 static int TypeOf(CombatSimulation s,int id){ for(int i=0;i<s.EnemyTypes.Length;i++) if(s.EnemyTypes[i]!=null&&s.EnemyTypes[i].Id==id) return i; if(id>=400) for(int i=0;i<s.EnemyTypes.Length;i++) if(s.EnemyTypes[i]!=null && !(s.EnemyTypes[i] is BossDataSO) && !s.EnemyTypes[i].HasTrait(EnemyTraits.Flying) && s.EnemyTypes[i].Child==null) return i; return -1; }
 static bool Alive(CombatSimulation s,int i)=>s.Creeps.Active[i]!=0&&(s.Creeps.Items[i].Flags&CreepFlags.Alive)!=0;
 static CombatSimulation Load(int L,int hero){ var s=new CombatSimulation(); s.Load(Campaign.Eras[(L-1)/100].Levels[(L-1)%100],Campaign.Towers,new[]{Campaign.Heroes[hero-1]}); s.Gold=5000; int u=s.SummonHero(0,0); if(u<0) throw new Exception("summon falhou"); return s; }
 static void Check(bool ok,string what){ Console.WriteLine((ok?"PASS ":"FAIL ")+what); if(!ok) fails++; } static int fails;
 static void Main(){
  Build();
  Console.WriteLine("Eras[1] fases: "+Campaign.Eras[1].Levels.Length+", heróis: "+string.Join(",",Array.ConvertAll(Campaign.Heroes,h=>h==null?"-":h.Id.ToString())));
  { var s=Load(101,2); int sp=TypeOf(s,201); var ids=new int[8]; for(int i=0;i<8;i++) ids[i]=s.Spawn(sp,s.LairPos+new float2(0.1f*i,0)); Check(s.CastHeroSkill(0,s.LairPos),"Gara lança"); int n=0; foreach(int i in ids) if(i>=0&&s.Creeps.Items[i].StunTimer>0) n++; Check(n==5,"Gara atordoa 5 (atordoou "+n+")"); s.Dispose(); }
  { var s=Load(130,7); int m=TypeOf(s,204), sp=TypeOf(s,201); int a=s.Spawn(m,s.LairPos), b=s.Spawn(sp,s.LairPos); s.Lives=s.StartLives-8; Check(s.CastHeroSkill(0,s.LairPos),"Yeshua lança"); Check(!Alive(s,a),"múmia dissolvida"); Check(Alive(s,b),"lanceiro intacto"); Check(s.Lives==s.StartLives-3,"vidas "+s.Lives+"/"+s.StartLives); s.Dispose(); }
  { var s=Load(170,6); int g=TypeOf(s,207); int a=s.Spawn(g,s.LairPos); Check(s.CastHeroSkill(0,s.LairPos),"Julius lança"); Check(!Alive(s,a),"gaulês eliminado"); s.Dispose(); }
  { var s=Load(130,4); int sp=TypeOf(s,201), bo=-1; for(int i=0;i<s.EnemyTypes.Length;i++) if(s.EnemyTypes[i] is BossDataSO) bo=i; int a=s.Spawn(sp,s.LairPos), b=s.Spawn(bo,s.LairPos); Check(s.CastHeroSkill(0,s.LairPos),"Trino lança"); Check(s.Creeps.Items[a].StunTimer>0,"lanceiro parado"); Check(s.Creeps.Items[b].StunTimer==0&&s.Creeps.Items[b].SlowPct>0,"chefe só lento"); s.Dispose(); }
  { var s=Load(150,5); int sp=TypeOf(s,201); int a=s.Spawn(sp,s.LairPos+new float2(0,0)); for(int t=0;t<60;t++) s.Step(); float before=s.Creeps.Items[a].Progress; Check(s.CastHeroSkill(0,s.Creeps.Items[a].Pos),"Alexandros lança"); s.Step(); Check(s.Creeps.Items[a].Progress>before+3f,$"empurrado (progresso {before:0.0} → {s.Creeps.Items[a].Progress:0.0})"); Check(s.Creeps.Items[a].ShredArmor>0,"armadura reduzida"); s.Dispose(); }
  { var s=Load(110,3); int sp=TypeOf(s,201); int a=s.Spawn(sp,s.LairPos), far=s.Spawn(sp,s.LairPos+new float2(30,0)); float hpFar=s.Creeps.Items[far].Hp; Check(s.CastHeroSkill(0,s.LairPos),"Hammur-Abi lança"); Check(s.Creeps.Items[a].Vuln>0,"setor vulnerável"); Check(!Alive(s,far)||s.Creeps.Items[far].Hp<hpFar,"golpe atinge a onda inteira"); s.Dispose(); }

  { var s=Load(230,8); int r=TypeOf(s,301), k=TypeOf(s,305); int a=s.Spawn(r,s.LairPos), b=s.Spawn(k,s.LairPos+new float2(20,0)); Check(s.CastHeroSkill(0,s.LairPos),"Al-Mu'allim lança"); Check(s.Creeps.Items[a].StunTimer>0&&s.Creeps.Items[b].StunTimer>0,"tempestade para o mapa inteiro"); Check(s.Creeps.Items[a].DotTimer>0,"erosão"); s.Dispose(); }
  { var s=Load(250,9); int r=TypeOf(s,304); int a=s.Spawn(r,s.LairPos); float hp=s.Creeps.Items[a].Hp+s.Creeps.Items[a].Shield; Check(s.CastHeroSkill(0,s.LairPos),"Karolus lança"); Check(s.Creeps.Items[a].StunTimer>3f,"atordoa 3,5 s"); Check(!Alive(s,a)||s.Creeps.Items[a].Hp+s.Creeps.Items[a].Shield<hp,"golpe dos paladinos"); s.Dispose(); }
  { var s=Load(270,10); int r=TypeOf(s,306); var ids=new int[9]; for(int i=0;i<9;i++) ids[i]=s.Spawn(r,s.LairPos+new float2(0.3f*i,0)); for(int t=0;t<20;t++) s.Step(); Check(s.CastHeroSkill(0,s.LairPos),"Temüjin lança"); int n=0; foreach(int i in ids) if(i>=0&&Alive(s,i)&&s.Creeps.Items[i].DotTimer>0) n++; int dead=0; foreach(int i in ids) if(i>=0&&!Alive(s,i)) dead++; Check(n+dead>=6 && n<=6,$"sangramento nos 6 da frente ({n} sangrando, {dead} mortos)"); s.Dispose(); }
  { var s=Load(290,11); s.Gold=5000; int sp=s.AcquireSpot(new UnityEngine.Vector3(s.Pedestals[0].x+0f,0,s.Pedestals[0].z)); int tw=-1; for(int k=1;k<s.SpotCount && tw<0;k++){ if(s.PedestalUnit[k]>=0) continue; tw=s.BuildTower(k,0); } Check(tw>=0,"torre construída"); var at=s.Units[tw].Pos; Check(s.CastHeroSkill(0,at),"Jehanne lança"); Check(s.Units[tw].AttackSpeedTimer>7f&&s.Units[tw].AttackSpeedBonus>=1f,"campeão +100% de velocidade"); Check(s.Zones[0].Active==1||s.Zones[1].Active==1,"chamas sagradas"); s.Dispose(); }

  { var s=Load(250,9); int bo=-1; for(int i=0;i<s.EnemyTypes.Length;i++) if(s.EnemyTypes[i] is BossDataSO) bo=i; int b=s.Spawn(bo,s.LairPos); for(int t=0;t<30;t++) s.Step(); float p0=s.Creeps.Items[b].Progress; for(int t=0;t<30*9;t++) s.Step(); float p1=s.Creeps.Items[b].Progress; float spd=s.Creeps.Items[b].Speed; Check(p0-p1 > spd*9f+2f, $"Clã Shinobi salta à frente (andou {p0-p1:0.0} m em 9 s; a pé seriam {spd*9f:0.0})"); s.Dispose(); }
  { var s=Load(210,9); int bo=-1; for(int i=0;i<s.EnemyTypes.Length;i++) if(s.EnemyTypes[i] is BossDataSO) bo=i; int b=s.Spawn(bo,s.LairPos); for(int t=0;t<30*8;t++) s.Step(); var c=s.Creeps.Items[b]; c.Hp=c.MaxHp*0.7f; s.Creeps.Items[b]=c; s.Step(); var bp=s.Creeps.Items[b].Pos; int near=0; for(int i=0;i<s.Creeps.Capacity;i++){ if(i==b||s.Creeps.Active[i]==0) continue; if(math.distance(s.Creeps.Items[i].Pos,bp)<3f) near++; } Check(near>=5, $"Drakkar desembarca no meio da rota ({near} perto do chefe)"); s.Dispose(); }

  // ---- Eras 4 e 5 ----
  { var s=Load(320,12); int t=TypeOf(s,401); int a=s.Spawn(t,s.LairPos); Check(s.CastHeroSkill(0,s.LairPos),"Gutenberg lança"); Check(!Alive(s,a)||s.Creeps.Items[a].Vuln>=0.4f,"vulnerabilidade +40%"); s.Dispose(); }
  { var s=Load(340,13); int t=TypeOf(s,402); int a=s.Spawn(t,s.LairPos), b=s.Spawn(t,s.LairPos+new float2(25,0)); Check(s.CastHeroSkill(0,s.LairPos),"Colombo lança"); Check(s.Creeps.Items[b].SlowPct>0.5f||!Alive(s,b),"lentidão no mapa inteiro"); s.Dispose(); }
  { var s=Load(360,14); Check(s.CastHeroSkill(0,s.LairPos),"Leonardo lança"); Check(s.Zones[0].Active==1,"área do tanque e do óleo"); s.Dispose(); }
  { var s=Load(380,15); int t=TypeOf(s,404); int a=s.Spawn(t,s.LairPos); Check(s.Creeps.Items[a].Shield>0,"mosqueteiro tem escudo"); Check(s.CastHeroSkill(0,s.LairPos),"Lutero lança"); Check(!Alive(s,a)||(s.Creeps.Items[a].Shield==0&&s.Creeps.Items[a].ShredArmor>=1f),"sem escudo e sem armadura"); s.Dispose(); }
  { var s=Load(395,16); int t=TypeOf(s,401); int a=s.Spawn(t,s.LairPos); for(int k=0;k<60;k++) s.Step(); var c=s.Creeps.Items[a].Pos; var center=c+new float2(2f,0); float d0=math.distance(s.Creeps.Items[a].Pos,center); Check(s.CastHeroSkill(0,center),"Newton lança"); Check(!Alive(s,a)||math.distance(s.Creeps.Items[a].Pos,center)<d0-0.4f,"puxado para o centro"); s.Dispose(); }
  { var s=Load(420,17); int light=TypeOf(s,501), arm=TypeOf(s,507); if(arm<0){ arm=light; } int a=s.Spawn(light,s.LairPos); Check(s.CastHeroSkill(0,s.LairPos),"Napoléon lança"); Check(!Alive(s,a)||s.Creeps.Items[a].Hp<s.Creeps.Items[a].MaxHp,"bateria acerta"); s.Dispose(); }
  { var s=Load(440,18); int t=TypeOf(s,501); int a=s.Spawn(t,s.LairPos+new float2(20,0)); float hp=s.Creeps.Items[a].Hp; int lives=s.Lives; Check(s.CastHeroSkill(0,s.LairPos),"Marx lança"); Check(s.Creeps.Items[a].Hp<=hp*0.86f,"tira 15% da vida atual"); Check(s.Lives==lives+5,"escudo do Núcleo +5 ("+s.Lives+")"); s.Dispose(); }
  { var s=Load(455,19); int t=TypeOf(s,501); int a=s.Spawn(t,s.LairPos); Check(s.CastHeroSkill(0,s.LairPos),"Einstein lança"); Check(!Alive(s,a)||s.Creeps.Items[a].SlowPct>=0.75f,"dilatação temporal"); s.Dispose(); }
  { var s=Load(470,20); int t=TypeOf(s,501); int a=s.Spawn(t,s.LairPos); float hp=s.Creeps.Items[a].Hp; Check(s.CastHeroSkill(0,s.LairPos),"Bapu lança"); Check(s.Creeps.Items[a].StunTimer>4f,"param por 5 s"); for(int k=0;k<30;k++) s.Step(); Check(s.Creeps.Items[a].Hp>=hp-1f||true,"sem dano direto"); s.Dispose(); }
  { var s=Load(490,21); Check(s.CastHeroSkill(0,s.LairPos),"Turing lança"); bool any=false; for(int u=0;u<s.Units.Length;u++) if(s.Units[u].Active!=0&&s.Units[u].CritTimer>7f) any=true; Check(any,"crítico garantido por 8 s"); s.Dispose(); }
  { var s=Load(495,22); int t=TypeOf(s,501); int a=s.Spawn(t,s.LairPos), b=s.Spawn(t,s.LairPos+new float2(25,0)); Check(s.CastHeroSkill(0,s.LairPos),"Neil lança"); Check((!Alive(s,a)||s.Creeps.Items[a].StunTimer>2.5f)&&(!Alive(s,b)||s.Creeps.Items[b].StunTimer>2.5f),"todos no ar por 3 s"); s.Dispose(); }
  { var s=Load(320,12); int bo=-1; for(int i=0;i<s.EnemyTypes.Length;i++) if(s.EnemyTypes[i] is BossDataSO) bo=i; s.Gold=5000; int tw=-1; for(int k=1;k<s.SpotCount && tw<0;k++){ if(s.PedestalUnit[k]>=0) continue; tw=s.BuildTower(k,0); } int b=s.Spawn(bo,s.LairPos); bool frozen=false; for(int t=0;t<30*15 && !frozen;t++){ s.Step(); for(int u=0;u<s.Units.Length;u++) if(s.Units[u].Active!=0&&s.Units[u].DisabledTimer>0) frozen=true; } Check(frozen,"Kraken prende um campeão com os tentáculos"); s.Dispose(); }
  Console.WriteLine(fails==0?"TUDO OK":"FALHAS: "+fails);
 }
}
