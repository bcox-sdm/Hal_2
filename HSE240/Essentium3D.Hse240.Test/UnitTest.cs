using Stateless;
using Stateless.Graph;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Enums;

namespace Essentium3D.Hse240.Test;

public class UnitTest
{
    [Fact]
    public void GenerateStateMachineDiagram()
    {
        StateMachine<MainState, MainTrigger> stateMachine = SMHse240.Create();

        string graph = UmlDotGraph.Format(stateMachine.GetInfo());

        StreamWriter DotFile = new StreamWriter(new FileStream("StateMachine.dot", FileMode.OpenOrCreate));
        DotFile.WriteLine(graph);
        DotFile.Close();
    }
}