using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public class SinLechugaDecorator : ComboDecorator
    {
       
        public SinLechugaDecorator(ComboComponent combo) : base(combo) { }

        
        public override double Costo => _combo.Costo - 4.99;

        
        public override string Descripcion => $"{_combo.Descripcion}\n\t- Sin Lechuga\t\t$-4.99";
    }
}
