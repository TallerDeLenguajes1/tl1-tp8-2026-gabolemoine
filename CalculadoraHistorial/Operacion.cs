using System;

namespace CalculadoraHistorial
{
    // El enum con los tipos de operaciones requeridos
    public enum TipoOperacion
    {
        Suma,
        Resta,
        Multiplicacion,
        Division,
        Limpiar
    }

    public class Operacion
    {
        private double resultadoAnterior;
        private double nuevoValor;
        private TipoOperacion operacion;

        // Propiedades públicas para acceder a los datos
        public double ResultadoAnterior { get => resultadoAnterior; }
        public double NuevoValor { get => nuevoValor; }
        public TipoOperacion OperacionTipo { get => operacion; }

        // Constructor para inicializar cada registro del historial
        public Operacion(double resultadoAnterior, double nuevoValor, TipoOperacion operacion)
        {
            this.resultadoAnterior = resultadoAnterior;
            this.nuevoValor = nuevoValor;
            this.operacion = operacion;
        }

        // Método auxiliar para mostrar la operación de forma limpia en el historial
        public void MostrarOperacion()
        {
            switch (operacion)
            {
                case TipoOperacion.Suma:
                    Console.WriteLine($"{resultadoAnterior} + {nuevoValor} = {resultadoAnterior + nuevoValor}");
                    break;
                case TipoOperacion.Resta:
                    Console.WriteLine($"{resultadoAnterior} - {nuevoValor} = {resultadoAnterior - nuevoValor}");
                    break;
                case TipoOperacion.Multiplicacion:
                    Console.WriteLine($"{resultadoAnterior} * {nuevoValor} = {resultadoAnterior * nuevoValor}");
                    break;
                case TipoOperacion.Division:
                    Console.WriteLine($"{resultadoAnterior} / {nuevoValor} = {resultadoAnterior / nuevoValor}");
                    break;
                case TipoOperacion.Limpiar:
                    Console.WriteLine($"Se limpió el historial. (Resultado anterior: {resultadoAnterior} -> Nuevo valor: 0)");
                    break;
            }
        }
    }
}