using System;
namespace UnityEditor {
 public static class AssetDatabase { public static System.Collections.Generic.Dictionary<string,UnityEngine.Object> Store=new System.Collections.Generic.Dictionary<string,UnityEngine.Object>(); public static T LoadAssetAtPath<T>(string p) where T: UnityEngine.Object => Store.TryGetValue(p,out var o)? o as T : null; public static void CreateAsset(UnityEngine.Object o,string p){ Store[p]=o; if(o!=null) o.name=System.IO.Path.GetFileNameWithoutExtension(p); } public static bool IsValidFolder(string p)=>true; public static string CreateFolder(string a,string b)=>""; public static void SaveAssets(){} public static void Refresh(){} }
 public static class EditorUtility { public static void SetDirty(UnityEngine.Object o){} }
 public class MenuItem : Attribute { public MenuItem(string s){} public MenuItem(string s,bool b,int p){} }
 public static class Undo { public static void RecordObject(UnityEngine.Object o,string s){} }
 namespace SceneManagement { public static class EditorSceneManager { public static void MarkSceneDirty(UnityEngine.SceneManagement.Scene s){} public static bool SaveOpenScenes()=>true; } }
}
namespace UnityEngine { public static class ColorUtility { public static bool TryParseHtmlString(string s,out Color c){c=new Color(1,1,1,1);return true;} } }
namespace ChronoDefense.Core { public class GameBootstrap : UnityEngine.MonoBehaviour { public ChronoDefense.Data.LevelDataSO Level; } }
