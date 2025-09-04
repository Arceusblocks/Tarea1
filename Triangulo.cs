using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea1
{
    class Triangulo
    {
        private float baseTri;
        private float altura;

        public Triangulo(float baseTri, float altura)
        {
            this.baseTri = baseTri;
            this.altura = altura;
        }

        public float CalcularArea()
        {
            return baseTri + altura;
        }
    }
}
