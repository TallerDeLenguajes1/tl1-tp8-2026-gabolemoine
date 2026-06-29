using System;

namespace ModuloToDo
{
    public class Tarea
    {
        //propiedades automaticas basicas
        private int tareaid;
        private string descripcion;
        private int duracion;

        public int TareaID {get => tareaid; set => tareaid = value;}
        public string Descripcion {get => descripcion; set => descripcion = value;}
        public int Duracion {get => duracion; set => duracion = value;}

        //Constructor: es el mismo metodo que se ejecuta automaticamente cuando hacemos "new tarea(...)"
        public Tarea (int id, string descripcion, int duracion)
        {
            this.tareaid = id;
            this.descripcion = descripcion;

            //validamos la duracion entre 10 y 100 como pide el enunciado
            if (duracion < 10)
            {
                this.duracion = 10;
            }
            else if (duracion > 100)
            {
                this.duracion = 100;
            }
            else
            {
                this.duracion = duracion;
            }
        }

        //mostrar
        public void MostrarTarea()
        {
            Console.WriteLine("ID: " +TareaID + " - Descipcion: " +Descripcion +" "+ Duracion +" min");
        }
    }
}