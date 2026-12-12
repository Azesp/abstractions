using System.Reflection;
var assembly=Assembly.Load("Azesp.Abstractions");
if(assembly.GetExportedTypes().Length!=0) throw new Exception("Unexpected public API");
