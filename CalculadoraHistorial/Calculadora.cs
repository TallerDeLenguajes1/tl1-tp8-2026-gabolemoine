using System;
using System.Collections.Generic;

namespace CalculadoraHistorial
{
    public class Calculadora
    {
        private double resultado;
        private List<Operacion> historial;

        // Propiedad para obtener el valor actual de la calculadora
        public double Resultado { get => resultado; }

        // Constructor
        public Calculadora()
        {
            this.resultado = 0;
            this.historial = new List<Operacion>();
        }

        public void Sumar(double termino)
        {
            double anterior = resultado;
            resultado += termino;
            // Guardamos en el historial
            historial.Add(new Operacion(anterior, termino, TipoOperacion.Suma));
        }

        public void Restar(double termino)
        {
            double anterior = resultado;
            resultado -= termino;
            historial.Add(new Operacion(anterior, termino, TipoOperacion.Resta));
        }

        public void Multiplicar(double termino)
        {
            double anterior = resultado;
            resultado *= termino;
            historial.Add(new Operacion(anterior, termino, TipoOperacion.Multiplicacion));
        }

        public void Dividir(double termino)
        {
            if (termino != 0)
            {
                double anterior = resultado;
                resultado /= termino;
                historial.Add(new Operacion(anterior, termino, TipoOperacion.Division));
            }
            else
            {
                Console.WriteLine("Error: No se puede dividir en cero.");
            }
        }

        public void Limpiar()
        {
            double anterior = resultado;
            resultado = 0;
            historial.Add(new Operacion(anterior, 0, TipoOperacion.Limpiar));
        }

        // Método para listar todo el historial en pantalla
        public void MostrarHistorial()
        {
            Console.WriteLine("\n--- HISTORIAL DE OPERACIONES ---");
            if (historial.Count == 0)
            {
                Console.WriteLine("No hay operaciones registradas.");
            }
            else
            {
                foreach (Operacion op in historial)
                {
                    op.MostrarOperacion();
                }
            }
            Console.WriteLine("--------------------------------");
        }
    }
}