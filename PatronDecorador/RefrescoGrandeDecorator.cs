using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public class RefrescoGrandeDecorator : ComboDecorator
    {
        public RefrescoGrandeDecorator(ComboComponent combo) : base(combo) { }

        public override double Costo => _combo.Costo + 14.99;

        public override string Descripcion => $"{_combo.Descripcion}\n\t- Cambio a Refresco Grande\t$14.99";
    }
}
