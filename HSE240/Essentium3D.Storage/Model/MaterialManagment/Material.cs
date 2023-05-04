// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class Material
    {
        [Key]
        public string Name { get; set; }

        public string Description { get; set; }
    }
}
