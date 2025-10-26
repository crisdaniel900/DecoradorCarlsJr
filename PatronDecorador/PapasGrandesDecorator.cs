using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public class PapasGrandesDecorator : ComboDecorator
    {
      
        public PapasGrandesDecorator(ComboComponent combo) : base(combo) { }

        
        public override double Costo => _combo.Costo + 19.99;

        
        public override string Descripcion => $"{_combo.Descripcion}\n\t- Cambio a Papas Grandes \t$19.99";
    }
}
