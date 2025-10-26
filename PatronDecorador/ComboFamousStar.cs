using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public class ComboFamousStar : ComboComponent
    {
       
        public override double Costo => 175.99;
        
        public override string Descripcion => "Combo Famous Star\t$175.99" +
            "\n\t- Hamburguesa\t\t$0.00" +
            "\n\t- Papas Medianas\t$0.00" +
            "\n\t- Refresco Mediano\t$0.00";
    }
}
