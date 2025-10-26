using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public abstract class ComboComponent
    {
        public abstract double Costo { get; }
        
        public abstract string Descripcion { get; }
    }
}
