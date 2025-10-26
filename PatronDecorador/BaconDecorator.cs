using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public class BaconDecorator : ComboDecorator
    {
       
        public BaconDecorator(ComboComponent combo) : base(combo) { }

      
        public override double Costo => _combo.Costo + 39;

        
        public override string Descripcion => $"{_combo.Descripcion}\n\t- Extra Bacon\t\t$39.00";
    }
}
