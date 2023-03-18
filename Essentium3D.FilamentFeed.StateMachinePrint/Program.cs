// See https://aka.ms/new-console-template for more information
using Essentium3D.FilamentBuffer.Enums;
using Essentium3D.FilamentBuffer.Models;
using Stateless.Graph;

Console.WriteLine("http://www.webgraphviz.com/");

Console.WriteLine($"{UmlDotGraph.Format(new CanisterStateMachine(CanisterState.Empty, 0, (s) => true, (s) => true).GetInfo())}");

Console.ReadKey();