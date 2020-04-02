using Essentium3D.HAL.Builder.Interfaces;


namespace Essentium3D.Archimedes
{
    public class ArchimedesWrapper
    {
        public IProduct Product { get;}
        public ArchimedesWrapper(IProduct product)
        {
            Product = product;
        }

        public AxisMethods AxisMethods => AxisMethods.Instance;
        //public PrinterMethods PrinterMethods => PrinterMethods.Instance;
    }
}
