//SISTEMA INVENTARIO

using System.Reflection;

var assembly = Assembly.GetExecutingAssembly();
var version = assembly.GetName().Version;

Console.WriteLine("==================================");
Console.WriteLine("=SISTEMA DE GESTION DE INVENTARIO=");
Console.WriteLine("==================================");
Console.WriteLine();
Console.WriteLine($"Version:{version}");
Console.WriteLine($"Plataforma: {Environment.OSVersion}");
Console.WriteLine($" .NET Version: {Environment.Version}");
Console.WriteLine();
Console.WriteLine("Estructura del proyecto:");
Console.WriteLine(" InventarioApp/");
Console.WriteLine("   |-- Program.cs");
Console.WriteLine("   |-- InventarioApp.csproj");
Console.WriteLine("   |-- gitignore");
Console.WriteLine("   |-- README.md");
Console.WriteLine("   |-- src/");
Console.WriteLine("   |-- Models/ ");
Console.WriteLine("Configuracion .csproj");
Console.WriteLine("Carpeta src/ creada");
Console.WriteLine("Metadatos configurados");
Console.WriteLine();
Console.WriteLine("Proximo paso:Agregar argumentos CLI y configuracion de repositorio de Github");
