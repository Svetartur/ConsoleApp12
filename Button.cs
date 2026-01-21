using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    class Button
    {
        public event EventHandler Click;

        public void Simulatic()
        {
            Click?.Invoke(this, EventArgs.Empty);
        }
    }
}
