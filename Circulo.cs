using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea1
{
    class Circulo
    {
        private float radio;

        public Circulo(float radio)
        {
            this.radio = radio;
        }

        public float CalcularArea()
        {
            return (float)(Math.PI * radio * radio);
        }
    }
}
