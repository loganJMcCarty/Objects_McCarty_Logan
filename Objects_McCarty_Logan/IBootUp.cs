using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects_McCarty_Logan
{
    // finds objects from other skripts in the program.
    internal interface IBootUp
    {

        public bool IsOn { get; set; }

        public void PowerOnOff();
    }
}
