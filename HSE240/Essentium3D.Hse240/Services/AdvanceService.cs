using CommonApp.Events;
using Essentium3D.Hse240.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class AdvanceService
    {
        private readonly IHse240 _controller;
        private readonly IServiceProvider _serviceProvider;

        public AdvanceService(IHse240 controller, IServiceProvider serviceProvider)
        {
            _controller = controller;
        }



    }
}
