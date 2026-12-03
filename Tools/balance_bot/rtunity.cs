using System;
namespace UnityEngine {

 public struct Vector2 { public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;} public static Vector2 zero=new Vector2(0,0), one=new Vector2(1,1); public float magnitude=>(float)System.Math.Sqrt(x*x+y*y); public float sqrMagnitude=>x*x+y*y; public Vector2 normalized=>magnitude>1e-6f?this/magnitude:zero;
  public static Vector2 operator/(Vector2 a,float b)=>new Vector2(a.x/b,a.y/b); public static implicit operator Vector2(Vector3 v)=>new Vector2(v.x,v.y); public static Vector2 operator-(Vector2 a)=>new Vector2(-a.x,-a.y);
  public static Vector2 operator+(Vector2 a,Vector2 b)=>new Vector2(a.x+b.x,a.y+b.y); public static Vector2 operator-(Vector2 a,Vector2 b)=>new Vector2(a.x-b.x,a.y-b.y); public static Vector2 operator*(Vector2 a,float b)=>new Vector2(a.x*b,a.y*b); public static float Dot(Vector2 a,Vector2 b)=>a.x*b.x+a.y*b.y; public static float Distance(Vector2 a,Vector2 b)=>(a-b).magnitude; }
 public struct Vector3 { public float x,y,z; public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;} public static Vector3 zero=new Vector3(0,0,0), one=new Vector3(1,1,1), up=new Vector3(0,1,0), forward=new Vector3(0,0,1), right=new Vector3(1,0,0);
  public float magnitude=>(float)System.Math.Sqrt(x*x+y*y+z*z); public float sqrMagnitude=>x*x+y*y+z*z; public Vector3 normalized=>magnitude>1e-6f?this/magnitude:zero;
  public static float Distance(Vector3 a,Vector3 b)=>(a-b).magnitude; public static float Dot(Vector3 a,Vector3 b)=>a.x*b.x+a.y*b.y+a.z*b.z; public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>a+(b-a)*t;
  public static Vector3 operator/(Vector3 a,float b)=>new Vector3(a.x/b,a.y/b,a.z/b); public static Vector3 operator-(Vector3 a)=>new Vector3(-a.x,-a.y,-a.z);
  public static Vector3 operator+(Vector3 a,Vector3 b)=>new Vector3(a.x+b.x,a.y+b.y,a.z+b.z); public static Vector3 operator-(Vector3 a,Vector3 b)=>new Vector3(a.x-b.x,a.y-b.y,a.z-b.z); public static Vector3 operator*(Vector3 a,float b)=>new Vector3(a.x*b,a.y*b,a.z*b); public static Vector3 operator*(float b,Vector3 a)=>a*b; }
 public struct Vector4 { public Vector4(float a,float b,float c,float d){} }
 public struct Rect { public float xMin,yMin,xMax,yMax; public float width=>xMax-xMin; public float height=>yMax-yMin;
  public static Rect MinMaxRect(float a,float b,float c,float d)=>new Rect{xMin=a,yMin=b,xMax=c,yMax=d}; public Rect(float x,float y,float w,float h){xMin=x;yMin=y;xMax=x+w;yMax=y+h;}
  public bool Contains(Vector2 p)=>p.x>=xMin&&p.x<=xMax&&p.y>=yMin&&p.y<=yMax; }
 public struct Bounds { public Vector3 center, extents; public Vector3 size{ get=>extents*2f; set=>extents=value*0.5f; } public Vector3 min{ get=>center-extents; set=>SetMinMax(value,max); } public Vector3 max{ get=>center+extents; set=>SetMinMax(min,value); }
  public Bounds(Vector3 c,Vector3 s){center=c;extents=s*0.5f;}
  public void SetMinMax(Vector3 mn,Vector3 mx){ extents=(mx-mn)*0.5f; center=mn+extents; }
  public void Encapsulate(Vector3 p){ Vector3 mn=min, mx=max; SetMinMax(new Vector3(System.Math.Min(mn.x,p.x),System.Math.Min(mn.y,p.y),System.Math.Min(mn.z,p.z)), new Vector3(System.Math.Max(mx.x,p.x),System.Math.Max(mx.y,p.y),System.Math.Max(mx.z,p.z))); }
  public void Expand(float f){ extents=extents+new Vector3(f,f,f)*0.5f; } public void Expand(Vector3 v){ extents=extents+v*0.5f; }
  public bool Contains(Vector3 p){ Vector3 a=min,b=max; return p.x>=a.x&&p.x<=b.x&&p.y>=a.y&&p.y<=b.y&&p.z>=a.z&&p.z<=b.z; } }
 public struct Color { public float r,g,b,a; public Color(float r,float g,float b,float a=1){this.r=r;this.g=g;this.b=b;this.a=a;} public static Color white,black,clear,magenta; public static Color operator*(Color c,float f)=>c; public static Color Lerp(Color a,Color b,float t)=>a; public static implicit operator Color(Color32 c)=>default; }
 public struct Color32 { public Color32(byte r,byte g,byte b,byte a){} public static implicit operator Color32(Color c)=>default; }
 public static class Mathf {  public static int RoundToInt(float f)=>(int)System.Math.Round(f); public static int CeilToInt(float f)=>(int)System.Math.Ceiling(f); public static int FloorToInt(float f)=>(int)System.Math.Floor(f); public static float Pow(float a,float b)=>(float)System.Math.Pow(a,b); public static float Max(float a,float b)=>a>b?a:b; public static int Max(int a,int b)=>a>b?a:b; public static float Min(float a,float b)=>a<b?a:b; public static int Min(int a,int b)=>a<b?a:b; public static float Clamp01(float v)=>v<0?0:v>1?1:v; public static int Clamp(int v,int a,int b)=>v<a?a:v>b?b:v; public static float Clamp(float v,float a,float b)=>v<a?a:v>b?b:v; public static float Abs(float v)=>System.Math.Abs(v); public static float Sqrt(float v)=>(float)System.Math.Sqrt(v); public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t); }
 public static class Debug { public static void LogWarning(object o, Object c=null){} public static void Log(object o){} public static void LogError(object o){} }
 public partial class Object { public string name; public static T FindAnyObjectByType<T>() where T:Object=>null; public static void Destroy(Object o){} public static implicit operator bool(Object o)=>o!=null; }
 public class ScriptableObject : Object { public static T CreateInstance<T>() where T:ScriptableObject=>System.Activator.CreateInstance<T>(); }
 public class Mesh : Object {} public class Material : Object {} public class GameObject : Object { public GameObject(string n, params System.Type[] t){} public GameObject(){} public T AddComponent<T>() where T:Component=>null; public Transform transform; public void SetActive(bool b){} public T GetComponent<T>()=>default; public UnityEngine.SceneManagement.Scene scene; } public class Sprite : Object { public static Sprite Create(Texture2D t,Rect r,Vector2 p,float ppu,uint e,SpriteMeshType m,Vector4 b)=>null; public static Sprite Create(Texture2D t,Rect r,Vector2 p,float ppu)=>null; } public class Texture2D : Object { public Texture2D(int w,int h,TextureFormat f,bool m){} public void SetPixel(int x,int y,Color c){} public void Apply(){} } public class AudioClip : Object {}
 public class CreateAssetMenuAttribute : Attribute { public string menuName, fileName; public int order; }
 public class TooltipAttribute : Attribute { public TooltipAttribute(string s){} }
 public class HeaderAttribute : Attribute { public HeaderAttribute(string s){} }
 public class RangeAttribute : Attribute { public RangeAttribute(float a,float b){} }
 public class MinAttribute : Attribute { public MinAttribute(float a){} }
 public class SerializeField : Attribute {} public class ColorUsageAttribute : Attribute { public ColorUsageAttribute(bool a,bool b=false){} } public class TextAreaAttribute : Attribute { public TextAreaAttribute(){} public TextAreaAttribute(int a,int b){} }
 public static class PlayerPrefs { public static string GetString(string k,string d)=>d; public static void SetString(string k,string v){} public static void Save(){} public static void DeleteKey(string k){} public static bool HasKey(string k)=>false; public static int GetInt(string k,int d)=>d; public static void SetInt(string k,int v){} }
 public static class JsonUtility { public static T FromJson<T>(string s)=>default; public static string ToJson(object o)=>""; }
 public enum FilterMode { Point, Bilinear } 
}
namespace UnityEngine.Localization { public class LocalizedString {} }
namespace UnityEngine.AddressableAssets { public class AssetReferenceGameObject { public bool RuntimeKeyIsValid()=>true;  } public class AssetReferenceSprite { } public class AssetReferenceT<T> { } public class AssetReferenceTexture2D {} public class AssetReference {} }
namespace UnityEngine.Rendering { }
namespace UnityEngine.Rendering { public class VolumeProfile : UnityEngine.Object {} }
namespace UnityEngine { public class MonoBehaviour : Component { } public class Component : Object { public GameObject gameObject; public Transform transform; public T GetComponentInChildren<T>()=>default; } public class Transform : Component { public void SetParent(Transform t,bool b){} } }
namespace UnityEngine { public enum TextureFormat { RGBA32 } public enum SpriteMeshType { FullRect, Tight } }
namespace UnityEngine.SceneManagement { public struct Scene { public string name; } public static class SceneManager { public static void LoadScene(string s){} public static Scene GetActiveScene()=>default; } }
