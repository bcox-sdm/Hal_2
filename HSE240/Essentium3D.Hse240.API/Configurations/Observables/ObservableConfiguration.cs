using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using Stateless;
using System.Reactive.Subjects;

namespace Essentium3D.Hse240.API.Configurations.Observables
{
    public static class ObservableConfiguration
    {
        public static void AddObservables(this IServiceCollection services)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }


            //StatusUpdate
            var subjectStatusUpdate = new Subject<StatusUpdate>();
            services.AddSingleton<IObservable<StatusUpdate>>(subjectStatusUpdate);
            services.AddSingleton<IObserver<StatusUpdate>>(subjectStatusUpdate);

        }
    }
}
