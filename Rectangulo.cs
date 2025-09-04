using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea1
{
    class Rectangulo
    {
        private float baseRect;
        private float altura;

        public Rectangulo(float baseRect, float altura)
        {
            this.baseRect = baseRect;
            this.altura = altura;
        }

        public float CalcularArea()
        {
            return baseRect + altura;
        }
    }
}
