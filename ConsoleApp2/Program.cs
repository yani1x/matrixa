using ConsoleMatrix;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("hello");

MyMatrix a = new MyMatrix();
a.InitRandom();

Console.WriteLine("-----A-----");
Console.WriteLine(a.ToString());


MyMatrix b = new MyMatrix();
b.InitRandom();
Console.WriteLine("-----B-----");
Console.WriteLine(b.ToString());

MyMatrix c = a.Add(b);
Console.WriteLine("-----A+B-----");
Console.WriteLine(c.ToString());

MyMatrix d = a.Minus(b);
Console.WriteLine("-----A-B-----");
Console.WriteLine(d.ToString());

MyMatrix f = a.mnzn(b);
Console.WriteLine("-----A*B-----");
Console.WriteLine(d.ToString());