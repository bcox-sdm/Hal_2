// See https://aka.ms/new-console-template for more information
using Essentium3D.SmartFeeder.Models;
using Essentium3D.SmartFeeder.Enums;
using Stateless.Graph;

Console.WriteLine("http://www.webgraphviz.com/");

CanisterState ReportState = CanisterState.Empty;
Console.WriteLine($"{UmlDotGraph.Format(new CanisterStateMachine(0, (s) => true, (s) => true, ref ReportState).GetInfo())}");

Console.ReadKey();