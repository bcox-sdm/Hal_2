using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Extensions
{
    public static class MachineExtensionsHse
    {
        public static void SetAGenData101<T>(this ProductBase prodBase, int reg, T val)
        {
            prodBase.Controller101.SetRegister($"AGenData[{reg}]", val);
        }

        public static T GetAGenData101<T>(this ProductBase prodBase, int reg)
        {
            return prodBase.Controller101.GetRegister<T>($"AGenData[{reg}]");
        }
    }
}
