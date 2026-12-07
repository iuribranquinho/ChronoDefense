// NUnit mínimo para rodar os testes EditMode fora do Unity (mono), junto com os stubs rtcore/rtunity/rteditor.
// Só o que os testes usam: [Test], [TestCase], [TestCaseSource], [SetUp], [TearDown], Assert.*, Assume.That, Is.InRange/LessThan.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace NUnit.Framework {
 [AttributeUsage(AttributeTargets.Method)] public class TestAttribute : Attribute {}
 [AttributeUsage(AttributeTargets.Method, AllowMultiple=true)] public class TestCaseAttribute : Attribute { public object[] Args; public TestCaseAttribute(params object[] a){Args=a;} }
 [AttributeUsage(AttributeTargets.Method, AllowMultiple=true)] public class TestCaseSourceAttribute : Attribute { public string Name; public TestCaseSourceAttribute(string n){Name=n;} }
 [AttributeUsage(AttributeTargets.Method)] public class SetUpAttribute : Attribute {}
 [AttributeUsage(AttributeTargets.Method)] public class TearDownAttribute : Attribute {}
 [AttributeUsage(AttributeTargets.Method)] public class OneTimeSetUpAttribute : Attribute {}
 [AttributeUsage(AttributeTargets.Method)] public class OneTimeTearDownAttribute : Attribute {}
 [AttributeUsage(AttributeTargets.Class)] public class TestFixtureAttribute : Attribute {}
 [AttributeUsage(AttributeTargets.Method|AttributeTargets.Class)] public class CategoryAttribute : Attribute { public CategoryAttribute(string s){} }
 public class AssertionException : Exception { public AssertionException(string m):base(m){} }
 public class IgnoreException : Exception { public IgnoreException(string m):base(m){} }
 public interface IConstraint { bool Matches(object o); string Desc {get;} }
 class Range : IConstraint { double a,b; public Range(double a,double b){this.a=a;this.b=b;} public bool Matches(object o){double v=Convert.ToDouble(o);return v>=a&&v<=b;} public string Desc=>$"in [{a},{b}]"; }
 class Less : IConstraint { double a; public Less(double a){this.a=a;} public bool Matches(object o)=>Convert.ToDouble(o)<a; public string Desc=>$"< {a}"; }
 public static class Is { public static IConstraint InRange(object a,object b)=>new Range(Convert.ToDouble(a),Convert.ToDouble(b)); public static IConstraint LessThan(object a)=>new Less(Convert.ToDouble(a)); }
 public static class Assume { public static void That(bool c,string m=null){ if(!c) throw new IgnoreException(m); } }
 public static class Assert {
  static void F(string m, string u){ throw new AssertionException(m + (string.IsNullOrEmpty(u)?"":" — "+u)); }
  static bool Num(object o)=> o is sbyte||o is byte||o is short||o is ushort||o is int||o is uint||o is long||o is ulong||o is float||o is double||o is decimal;
  static bool Eq(object e,object a){ if(e==null||a==null) return e==null&&a==null; if(Num(e)&&Num(a)) return Convert.ToDouble(e)==Convert.ToDouble(a); if(e is IEnumerable ee && a is IEnumerable ae && !(e is string)) return ee.Cast<object>().SequenceEqual(ae.Cast<object>()); return e.Equals(a); }
  public static void AreEqual(object e,object a,string m=null,params object[] p){ if(!Eq(e,a)) F($"esperado {e}, veio {a}", Fmt(m,p)); }
  public static void AreEqual(double e,double a,double d,string m=null,params object[] p){ if(Math.Abs(e-a)>d) F($"esperado {e}±{d}, veio {a}", Fmt(m,p)); }
  public static void AreNotEqual(object e,object a,string m=null,params object[] p){ if(Eq(e,a)) F($"não esperado {e}", Fmt(m,p)); }
  public static void AreSame(object e,object a,string m=null,params object[] p){ if(!ReferenceEquals(e,a)) F("não é o mesmo objeto", Fmt(m,p)); }
  public static void IsTrue(bool c,string m=null,params object[] p){ if(!c) F("esperado true", Fmt(m,p)); }
  public static void IsFalse(bool c,string m=null,params object[] p){ if(c) F("esperado false", Fmt(m,p)); }
  public static void True(bool c,string m=null,params object[] p)=>IsTrue(c,m,p); public static void False(bool c,string m=null,params object[] p)=>IsFalse(c,m,p);
  public static void IsNotNull(object o,string m=null,params object[] p){ if(o==null || (o is UnityEngine.Object uo && !uo)) F("esperado não-nulo", Fmt(m,p)); }
  public static void IsNull(object o,string m=null,params object[] p){ if(o!=null && !(o is UnityEngine.Object uo && !uo)) F("esperado nulo", Fmt(m,p)); }
  static int C(object a,object b)=>Convert.ToDouble(a).CompareTo(Convert.ToDouble(b));
  public static void Greater(object a,object b,string m=null,params object[] p){ if(!(C(a,b)>0)) F($"{a} > {b}", Fmt(m,p)); }
  public static void GreaterOrEqual(object a,object b,string m=null,params object[] p){ if(!(C(a,b)>=0)) F($"{a} >= {b}", Fmt(m,p)); }
  public static void Less(object a,object b,string m=null,params object[] p){ if(!(C(a,b)<0)) F($"{a} < {b}", Fmt(m,p)); }
  public static void LessOrEqual(object a,object b,string m=null,params object[] p){ if(!(C(a,b)<=0)) F($"{a} <= {b}", Fmt(m,p)); }
  public static void That(object a, IConstraint c, string m=null,params object[] p){ if(!c.Matches(a)) F($"{a} {c.Desc}", Fmt(m,p)); }
  public static void That(bool c, string m=null,params object[] p){ IsTrue(c,m,p); }
  public static void Fail(string m=null,params object[] p){ F("Fail", Fmt(m,p)); }
  public static void Ignore(string m=null){ throw new IgnoreException(m); }
  public static void Pass(string m=null){}
  static string Fmt(string m,object[] p)=> m==null?null:(p!=null&&p.Length>0?string.Format(m,p):m);
 }
}
namespace UnityEngine { public partial class Object { public static void DestroyImmediate(Object o, bool b=false){} } }
public static class TestRunnerMain {
 public static int Main(string[] args){
  ChronoDefense.Editor.MvpDataGenerator.Generate();
  int pass=0, fail=0, ign=0; var asm=Assembly.GetExecutingAssembly();
  foreach(var t in asm.GetTypes().Where(t=>t.IsClass && !t.IsAbstract && t.GetMethods().Any(m=>m.GetCustomAttributes(typeof(NUnit.Framework.TestAttribute),true).Any()||m.GetCustomAttributes(typeof(NUnit.Framework.TestCaseAttribute),true).Any()||m.GetCustomAttributes(typeof(NUnit.Framework.TestCaseSourceAttribute),true).Any())).OrderBy(t=>t.FullName)){
   if(args.Length>0 && !t.FullName.Contains(args[0])) continue;
   var setup=t.GetMethods().Where(m=>m.GetCustomAttributes(typeof(NUnit.Framework.SetUpAttribute),true).Any()).ToArray();
   var tear=t.GetMethods().Where(m=>m.GetCustomAttributes(typeof(NUnit.Framework.TearDownAttribute),true).Any()).ToArray();
   foreach(var m in t.GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static)){
    var cases=new List<object[]>();
    if(m.GetCustomAttributes(typeof(NUnit.Framework.TestAttribute),true).Any() && m.GetParameters().Length==0) cases.Add(new object[0]);
    foreach(NUnit.Framework.TestCaseAttribute tc in m.GetCustomAttributes(typeof(NUnit.Framework.TestCaseAttribute),true)) cases.Add(tc.Args);
    foreach(NUnit.Framework.TestCaseSourceAttribute ts in m.GetCustomAttributes(typeof(NUnit.Framework.TestCaseSourceAttribute),true)){
     object src=null; var f=t.GetField(ts.Name,BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic); var pr=t.GetProperty(ts.Name,BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic); var mm=t.GetMethod(ts.Name,BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);
     src = f!=null?f.GetValue(null): pr!=null?pr.GetValue(null): mm!=null?mm.Invoke(null,null):null;
     if(src is IEnumerable e) foreach(var o in e) cases.Add(o is object[] oa ? oa : new[]{o});
    }
    foreach(var c in cases){
     string name=t.Name+"."+m.Name+(c.Length>0?"("+string.Join(",",c)+")":"");
     object inst=m.IsStatic?null:Activator.CreateInstance(t);
     try{
      foreach(var s in setup) s.Invoke(inst,null);
      var ps=m.GetParameters(); var conv=new object[ps.Length]; for(int i=0;i<ps.Length;i++) conv[i]= c[i]==null?null: (ps[i].ParameterType.IsEnum? Enum.ToObject(ps[i].ParameterType,c[i]) : (c[i] is IConvertible && ps[i].ParameterType.IsPrimitive? Convert.ChangeType(c[i],ps[i].ParameterType): c[i]));
      m.Invoke(inst,conv); pass++;
     } catch(TargetInvocationException ex){ var ie=ex.InnerException; if(ie is NUnit.Framework.IgnoreException){ign++; Console.WriteLine("IGN  "+name);} else {fail++; Console.WriteLine("FAIL "+name+": "+ie.GetType().Name+": "+ie.Message.Split('\n')[0]); if(!(ie is NUnit.Framework.AssertionException)) Console.WriteLine("     "+(ie.StackTrace??"").Split('\n').FirstOrDefault()); } }
     finally{ try{ foreach(var s in tear) s.Invoke(inst,null);}catch{} }
    }
   }
  }
  Console.WriteLine($"\n{pass} passaram, {fail} falharam, {ign} ignorados"); return fail>0?1:0;
 }
}
