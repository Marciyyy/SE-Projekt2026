

using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace SoftwareEngineering_v1
{
    internal class PV_Class
    {
        private int NrOfModules;
        private int PowerOfModules;

        public PV_Class(int NrOfModulesInput, int PowerOfModulesInput)
        {
            this.NrOfModules = NrOfModulesInput;
            this.PowerOfModules = PowerOfModulesInput;
        }

        public int getNrOfModules()
        {
            return this.NrOfModules;
        }

        public int getPowerOfModules()
        {
            return this.PowerOfModules;
        }
    }
}

