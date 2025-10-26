using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronDecorador
{
    public abstract class ComboDecorator : ComboComponent
    {
        protected ComboComponent _combo;
        // 5 referencias
        public ComboDecorator(ComboComponent combo)
        {
            _combo = combo;
        }
    }
}
