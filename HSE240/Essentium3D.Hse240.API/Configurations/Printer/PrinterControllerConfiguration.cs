using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse240.API.Configurations.Printer
{
    public static  class PrinterControllerConfiguration
    {
        public static void AddPrinterHandlers(this IServiceCollection services)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            services.AddSingleton<IProduct, Essentium3D.Hse240.Models.Hse240>();
            //services.AddSingleton<IHse240Peripherals>(x => (IHse240Peripherals)x.GetRequiredService<IProduct>());

        }
    }
}
