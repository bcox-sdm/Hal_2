using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Essentium3D.Agito.Core;
namespace Essentium3D.Archimedes
{
    public class RegisterMethods
    {
        public void ReadRegister(Register register)
        {

        }

        public void WriteRegister(Register register)
        {

        }

        public Register GetRegisterByName(List<Register> registers, string name)
        {
            return registers.Where(r => r.Name == name).FirstOrDefault();
        }

        public Register GetRegisterByName(List<Register> registers, string name, string suffix)
        {
            string registerName = string.Format("{0}{1}", name, suffix);
            return registers.Where(r => r.Name == registerName).FirstOrDefault();
        }

        public Register GetRegisterByCode(List<Register> registers, string code)
        {
            return registers.Where(r => r.Code == code).FirstOrDefault();
        }

        public List<Register> GetRegistersListByControllerPort(List<Register> registers, string controllerPort)
        {
            return registers.Where(r => r.ControllerPort == controllerPort).ToList();
        }

        public List<Register> GetRegistersByArrayType(List<Register> registers, string arrayType)
        {
            return registers.Where(r => r.ArrayType == arrayType).ToList();
        }

        public string GetRegisterCode(Register register)
        {
            return register.ToString();
        }
    }
}
