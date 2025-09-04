using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea1
{
    class Menu
    {
        public void Execute()
        {
            Console.WriteLine("Programa de cálculo de áreas");
            ShowMenu();
        }

        private void ShowMenu()
        {
            bool menuActivo = true;
            while (menuActivo)
            {
                Console.WriteLine("MENÚ PRINCIPAL");
                Console.WriteLine("Selecciona la figura para calcular su área:");
                Console.WriteLine("1. Rectángulo");
                Console.WriteLine("2. Círculo");
                Console.WriteLine("3. Triángulo");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        CalcularAreaRectangulo();
                        break;
                    case "2":
                        CalcularAreaCirculo();
                        break;
                    case "3":
                        CalcularAreaTriangulo();
                        break;
                    case "0":
                        menuActivo = false;
                        Console.WriteLine("Gracias por usar el programa");
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }

                if (option != "0" && menuActivo)
                {
                    menuActivo = PreguntarContinuar();
                }
            }
        }

        private void CalcularAreaRectangulo()
        {
            Console.WriteLine("RECTÁNGULO");
            float baseRect = GetFloatPositivo("Ingresa la base del rectángulo: ");
            float altura = GetFloatPositivo("Ingresa la altura del rectángulo: ");

            Rectangulo rectangulo = new Rectangulo(baseRect, altura);
            float area = rectangulo.CalcularArea();

            Console.WriteLine($"El área del rectángulo es: {area:F2}");
        }

        private void CalcularAreaCirculo()
        {
            Console.WriteLine("CÍRCULO");
            float radio = GetFloatPositivo("Ingresa el radio del círculo: ");

            Circulo circulo = new Circulo(radio);
            float area = circulo.CalcularArea();

            Console.WriteLine($"El área del círculo es: {area:F2}");
        }

        private void CalcularAreaTriangulo()
        {
            Console.WriteLine("TRIÁNGULO");
            float baseTri = GetFloatPositivo("Ingresa la base del triángulo: ");
            float altura = GetFloatPositivo("Ingresa la altura del triángulo: ");

            Triangulo triangulo = new Triangulo(baseTri, altura);
            float area = triangulo.CalcularArea();

            Console.WriteLine($"El área del triángulo es: {area:F2}");
        }

        private float GetFloatPositivo(string mensaje)
        {
            float valor = 0;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write(mensaje);
                string input = Console.ReadLine();

                if (float.TryParse(input, out valor) && valor > 0)
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Debe ingresar un número positivo válido");
                }
            }

            return valor;
        }

        private bool PreguntarContinuar()
        {
            Console.WriteLine("¿Deseas calcular el área de otra figura? (Si/No)");
            string respuesta = Console.ReadLine().ToLower();

            return respuesta == "Si" || respuesta == "si";
        }
    }
}
