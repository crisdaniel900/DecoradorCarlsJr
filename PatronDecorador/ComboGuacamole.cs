using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public class ComboGuacamole : ComboComponent
    {
       
        public override double Costo => 194.99;
        
        public override string Descripcion => "Combo Guacamole Bacon\t$194.99" +
            "\n\t- Hamburguesa\t\t$0.00" +
            "\n\t- Papas Medianas\t$0.00" +
            "\n\t- Refresco Mediano\t$0.00";
    }
}
