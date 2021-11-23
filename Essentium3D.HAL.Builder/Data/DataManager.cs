using Essentium3D.HAL.Builder.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Data
{
    public class DataManager
    {
        private readonly DataManager _instance;
        private readonly IProduct _product;

        public static DataManager Instance { get; }

        public IProduct Product => _product;

        public DataManager(IProduct product)
        {
            _product = product ?? throw new ArgumentNullException($"{typeof(IProduct).Name} cannot be null.");
        }

        //TODO: JM: //Commented to Build
        /*
        private DataManager GetDataManager()
        {
            if (_instance == null)
            {
                _instance = new DataManager(); // Need to pass argument to ctor
            }
        }
        */
    }
}
