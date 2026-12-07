// Versões FUNCIONAIS (não Unity) de Mathematics/Collections/Jobs para rodar a simulação no mono.
using System;
namespace Unity.Mathematics {
 public struct float2 { public float x,y; public float2(float x,float y){this.x=x;this.y=y;} public float2(float v){x=y=v;}
  public static float2 operator+(float2 a,float2 b)=>new float2(a.x+b.x,a.y+b.y); public static float2 operator-(float2 a,float2 b)=>new float2(a.x-b.x,a.y-b.y);
  public static float2 operator-(float2 a)=>new float2(-a.x,-a.y);
  public static float2 operator*(float2 a,float b)=>new float2(a.x*b,a.y*b); public static float2 operator*(float b,float2 a)=>new float2(a.x*b,a.y*b);
  public static float2 operator*(float2 a,float2 b)=>new float2(a.x*b.x,a.y*b.y); public static float2 operator/(float2 a,float b)=>new float2(a.x/b,a.y/b);
  public static float2 operator/(float2 a,float2 b)=>new float2(a.x/b.x,a.y/b.y);
  public static float2 operator+(float2 a,float b)=>new float2(a.x+b,a.y+b);
  public static implicit operator float2(float v)=>new float2(v); public float2 yx=>new float2(y,x); public static readonly float2 zero=default;
  public static implicit operator float2(int2 v)=>new float2(v.x,v.y);
  public static bool2 operator==(float2 a,float2 b)=>new bool2{x=a.x==b.x,y=a.y==b.y}; public static bool2 operator!=(float2 a,float2 b)=>new bool2{x=a.x!=b.x,y=a.y!=b.y};
  public override bool Equals(object o)=>o is float2 f && f.x==x && f.y==y; public override int GetHashCode()=>x.GetHashCode()^y.GetHashCode(); public override string ToString()=>$"({x:0.00},{y:0.00})"; }
 public struct bool2 { public bool x,y; }
 public struct float4 { public float x,y,z,w; public float4(float x,float y,float z,float w){this.x=x;this.y=y;this.z=z;this.w=w;} public float4(float2 xy,float z,float w){x=xy.x;y=xy.y;this.z=z;this.w=w;} public float2 xy=>new float2(x,y); }
 public struct float3 { public float x,y,z; public float3(float x,float y,float z){this.x=x;this.y=y;this.z=z;} public float2 xz=>new float2(x,z); public float2 xy=>new float2(x,y);
  public static implicit operator float3(float v)=>new float3(v,v,v); public static float3 operator+(float3 a,float3 b)=>new float3(a.x+b.x,a.y+b.y,a.z+b.z); public static float3 operator*(float3 a,float b)=>new float3(a.x*b,a.y*b,a.z*b); }
 public struct int2 { public int x,y; public int2(int x,int y){this.x=x;this.y=y;} public static implicit operator int2(int v)=>new int2(v,v);
  public static int2 operator+(int2 a,int2 b)=>new int2(a.x+b.x,a.y+b.y); public static int2 operator-(int2 a,int2 b)=>new int2(a.x-b.x,a.y-b.y); public static int2 operator*(int2 a,int b)=>new int2(a.x*b,a.y*b);
  public static explicit operator int2(float2 f)=>new int2((int)f.x,(int)f.y); }
 public struct Random { uint s; public Random(uint seed){s=seed==0?1u:seed;} uint N(){ s^=s<<13; s^=s>>17; s^=s<<5; return s; }
  public uint NextUInt()=>N(); public float NextFloat()=>(N()>>8)*(1f/16777216f); public float NextFloat(float a,float b)=>a+(b-a)*NextFloat(); public float2 NextFloat2(float2 a,float2 b)=>new float2(NextFloat(a.x,b.x),NextFloat(a.y,b.y));
  public int NextInt(int a,int b)=>b<=a?a:a+(int)(N()%(uint)(b-a)); public float2 NextFloat2Direction(){ float t=NextFloat()*6.2831853f; return new float2((float)Math.Cos(t),(float)Math.Sin(t)); } }
 public static class math {
  public static float ceil(float f)=>(float)Math.Ceiling(f); public static float floor(float f)=>(float)Math.Floor(f); public static float2 floor(float2 f)=>new float2(floor(f.x),floor(f.y));
  public static float round(float f)=>(float)Math.Round(f); public static float sqrt(float f)=>(float)Math.Sqrt(f); public static float pow(float a,float b)=>(float)Math.Pow(a,b);
  public static float clamp(float v,float a,float b)=>v<a?a:v>b?b:v; public static int clamp(int v,int a,int b)=>v<a?a:v>b?b:v; public static int2 clamp(int2 v,int2 a,int2 b)=>new int2(clamp(v.x,a.x,b.x),clamp(v.y,a.y,b.y));
  public static float dot(float2 a,float2 b)=>a.x*b.x+a.y*b.y; public static float lengthsq(float2 a)=>dot(a,a); public static float length(float2 a)=>sqrt(lengthsq(a));
  public static float distancesq(float2 a,float2 b)=>lengthsq(a-b); public static float distance(float2 a,float2 b)=>length(a-b);
  public static float lerp(float a,float b,float t)=>a+(b-a)*t; public static float2 lerp(float2 a,float2 b,float t)=>a+(b-a)*t;
  public static float max(float a,float b)=>a>b?a:b; public static int max(int a,int b)=>a>b?a:b; public static float2 max(float2 a,float2 b)=>new float2(max(a.x,b.x),max(a.y,b.y));
  public static float min(float a,float b)=>a<b?a:b; public static int min(int a,int b)=>a<b?a:b; public static float2 min(float2 a,float2 b)=>new float2(min(a.x,b.x),min(a.y,b.y));
  public static uint max(uint a,uint b)=>a>b?a:b; public static uint min(uint a,uint b)=>a<b?a:b;
  public static float2 normalize(float2 a)=>a/length(a); public static float2 normalizesafe(float2 a)=>normalizesafe(a,default); public static float2 normalizesafe(float2 a,float2 d){ float l=lengthsq(a); return l>1e-12f? a/sqrt(l):d; }
  public static float saturate(float a)=>clamp(a,0f,1f); public static float abs(float a)=>Math.Abs(a); public static float2 abs(float2 a)=>new float2(abs(a.x),abs(a.y)); public static int abs(int a)=>Math.Abs(a);
  public static float select(float a,float b,bool c)=>c?b:a; public static float sign(float a)=>Math.Sign(a); public static float exp(float a)=>(float)Math.Exp(a); public static float sin(float a)=>(float)Math.Sin(a); public static float cos(float a)=>(float)Math.Cos(a); public static float atan2(float a,float b)=>(float)Math.Atan2(a,b); public static float cmax(float2 a)=>max(a.x,a.y);
  public static float frac(float a)=>a-(float)Math.Floor(a); public static float radians(float d)=>d*0.0174532925f; public static float2 sign(float2 a)=>new float2(Math.Sign(a.x),Math.Sign(a.y));
  public const float PI=3.14159265f; }
}
namespace Unity.Collections {
 public enum Allocator { Temp, TempJob, Persistent }
 public enum NativeArrayOptions { ClearMemory, UninitializedMemory }
 public struct NativeArray<T> : IDisposable where T : struct { T[] a;
  public NativeArray(int n, Allocator al, NativeArrayOptions o=NativeArrayOptions.ClearMemory){ a=new T[n]; }
  public NativeArray(T[] src, Allocator al){ a=(T[])src.Clone(); }
  public T this[int i]{ get=>a[i]; set=>a[i]=value; } public int Length=>a==null?0:a.Length; public bool IsCreated=>a!=null; public void Dispose(){ a=null; }
  public void CopyFrom(T[] s){ Array.Copy(s,a,s.Length); } public void CopyFrom(NativeArray<T> s){ Array.Copy(s.a,a,s.a.Length); } public T[] ToArray()=>(T[])a.Clone();
  public ReadOnly AsReadOnly()=>new ReadOnly{a=a}; public struct ReadOnly { internal T[] a; public T this[int i]=>a[i]; public int Length=>a.Length; } }
 public class ReadOnlyAttribute : Attribute {} public class WriteOnlyAttribute : Attribute {}
 public class NativeDisableParallelForRestrictionAttribute : Attribute {}
 namespace LowLevel.Unsafe { public class NativeDisableContainerSafetyRestrictionAttribute : Attribute {} }
}
namespace Unity.Jobs {
 public struct JobHandle { public void Complete(){} public bool IsCompleted=>true; public static JobHandle CombineDependencies(JobHandle a,JobHandle b)=>a; }
 public interface IJob { void Execute(); } public interface IJobParallelFor { void Execute(int i); }
 public static class IJobExtensions { public static JobHandle Schedule<T>(this T j, JobHandle d=default) where T:struct,IJob{ j.Execute(); return d; } public static void Run<T>(this T j) where T:struct,IJob{ j.Execute(); } }
 public static class IJobParallelForExtensions { public static JobHandle Schedule<T>(this T j,int n,int b,JobHandle d=default) where T:struct,IJobParallelFor{ for(int i=0;i<n;i++) j.Execute(i); return d; } public static void Run<T>(this T j,int n) where T:struct,IJobParallelFor{ for(int i=0;i<n;i++) j.Execute(i); } }
}
namespace Unity.Burst { public class BurstCompileAttribute : Attribute { public BurstCompileAttribute(){} public bool FloatMode; public bool CompileSynchronously; } }
