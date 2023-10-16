using Common.Events;
using Essentium3D.Internal.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Models.Observers
{
    public class ObserversList
    {
        private readonly List<Object> _subjects;

        public ObserversList() {
            _subjects = new List<Object>();
            
            var subjectStatusUpdate = new Subject<StatusUpdate>();
            _subjects.Add(subjectStatusUpdate);

            var subjectPreHeatStatus = new Subject<PreHeatStatus>();
            _subjects.Add(subjectPreHeatStatus);

            var subjectPrintStatus = new Subject<PrintStatus>();
            _subjects.Add(subjectPrintStatus);

            var subjectSwapToolHeadStatus = new Subject<SwapToolHeadStatus>();
            _subjects.Add(subjectSwapToolHeadStatus);

            var subjectEventsMsg = new Subject<EventsMsg>();
            _subjects.Add(subjectEventsMsg);
            
        }

        public virtual IObserver<T> GetObserver<T>() { 
            foreach(var observer in _subjects)
            {
                Type type = observer.GetType();
                if (type.IsGenericType && type.GetGenericTypeDefinition()
                                == typeof(Subject<>)) {
                    Type itemType = type.GetGenericArguments()[0];
                    Type typeParameterType = typeof(T);
                    if (typeParameterType == itemType){
                        return (IObserver<T>)observer;
                    }

                }

            }
            return null;
        }

        public virtual IObservable<T> GetObservable<T>()
        {
            foreach (var observer in _subjects)
            {
                Type type = observer.GetType();
                if (type.IsGenericType && type.GetGenericTypeDefinition()
                                == typeof(Subject<>))
                {
                    Type itemType = type.GetGenericArguments()[0];
                    Type typeParameterType = typeof(T);
                    if (typeParameterType == itemType)
                    {
                        return (IObservable<T>)observer;
                    }

                }

            }
            return null;
        }

    }
}
