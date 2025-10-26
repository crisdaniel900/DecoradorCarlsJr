using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public class ExtraQuesoDecorator : ComboDecorator
    {
        // 1 referencia
        public ExtraQuesoDecorator(ComboComponent combo) : base(combo) { }

        // 7 referencias
        public override double Costo => _combo.Costo + 29.99;

        // 8 referencias
        public override string Descripcion => $"{_combo.Descripcion}\n\t- Extra Queso\t\t$29.99";
    }
}
