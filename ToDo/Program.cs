using System;
using System.Collections.Generic;
using ModuloToDo;

//creacion de la primera lista para tareas pendientes
List<Tarea> tareasPendientes = new List<Tarea>();

//creamos una lista para tareas realizadas
List<Tarea> tareasRealizadas = new List<Tarea>();

Console.WriteLine("Lista de tareas inicializadas con exito");

// objeto random para generar la duracion 
Random rand = new Random();

//arreglo de descipciones para que las tareas tengan nombres logicos

string[] descipcionesEjemplos =
{
    "Controlar stock en deposito",
    "Preparar pedido para sucursal",
    "Cargar camión de distribución",
    "Revisar facturas pendientes",
    "Limpiar área de empaque",
    "Organizar estanterías de mercadería",
    "Auditar productos devueltos"
};

int cantidadTareas = 0;
int controlCarga = 0;

//solicitamos al usuario la cantidad de tareas a crear de forma segura

do
{
    Console.WriteLine("Cuantas tareas desea generar para el empleado?: ");
    if(int.TryParse(Console.ReadLine(), out cantidadTareas) && cantidadTareas > 0)
    {
        controlCarga = 1;
    }
    else
    {
        Console.WriteLine ("Ingrese un numero mayor a cero");
    }
}while(controlCarga == 0);

// bucle para crear las N tareas

for (int i = 0; i < cantidadTareas; i++)
{
    //el ID comienza en 1000 y se autoincrementa con la indice i (1000, 1001, 1002, etc)
    int idAuto = 1000 + i;
    string descAleatoria = descipcionesEjemplos[rand.Next(descipcionesEjemplos.Length)];

    // Generamos una duración aleatoria entre 10 y 100 (rand.Next es exclusivo en el tope, por eso va 101)
    int duracionAleatoria = rand.Next(10,101);

    //creamos el objeto Tarea usando nuestro constructor
    Tarea nuevaTarea = new Tarea(idAuto, descAleatoria,  duracionAleatoria);

    //Agregamos la tarea directamente a la lista de pendientes
    tareasPendientes.Add(nuevaTarea);
}

Console.WriteLine("Se generaron "+ cantidadTareas + " pendientes");

Console.Clear();

int opcionMenu = 0;

do
{
    Console.WriteLine("\n==========================================");
    Console.WriteLine("          MENÚ PRINCIPAL - ToDo           ");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Mostrar todas las tareas (Pendientes y Realizadas)");
    Console.WriteLine("2. Mover una tarea de Pendiente a Realizada");
    Console.WriteLine("3. Buscar tarea pendiente por descripción");
    Console.WriteLine("4. Salir del programa");
    Console.WriteLine("==========================================");
    Console.Write("Elija una opción (1-4): ");

    if (int.TryParse(Console.ReadLine(), out opcionMenu))
    {
        switch (opcionMenu)
        {
            case 1:
                Console.WriteLine("\n--- OPCIÓN 1: LISTADO COMPLETO ---");
                Console.WriteLine("\n>>> TAREAS PENDIENTES <<<");
                if (tareasPendientes.Count == 0)
                {
                    Console.WriteLine("No hay tareas pendientes.");
                }
                else
                {
                    foreach (Tarea t in tareasPendientes)
                    {
                        t.MostrarTarea();
                    }
                }

                Console.WriteLine("\n>>> TAREAS REALIZADAS <<<");
                if (tareasRealizadas.Count == 0)
                {
                    Console.WriteLine("No hay tareas realizadas todavía.");
                }
                else
                {
                    foreach (Tarea t in tareasRealizadas)
                    {
                        t.MostrarTarea();
                    }
                }
                break;

            case 2:
                Console.WriteLine("\n--- MARCAR TAREA COMO REALIZADA ---");
    
                if (tareasPendientes.Count == 0)
                {
                    Console.WriteLine("No hay tareas pendientes para realizar.");
                }
                else
                {
                    // Mostramos las pendientes para que el usuario vea los IDs disponibles
                    Console.WriteLine("Tareas pendientes actuales:");
                    foreach (Tarea t in tareasPendientes)
                    {
                        t.MostrarTarea();
                    }

                    Console.Write("\nIngrese el ID de la tarea que desea marcar como REALIZADA: ");
                    if (int.TryParse(Console.ReadLine(), out int idBuscado))
                    {
                        // Buscamos la tarea usando el método Find con una expresión Lambda (=>)
                        // Esto busca en la lista una tarea 'x' cuyo TareaID sea igual al idBuscado
                        Tarea tareaEncontrada = tareasPendientes.Find(x => x.TareaID == idBuscado)!;

                        if (tareaEncontrada != null)
                        {
                            // ¡La magia de las listas genéricas!
                            tareasRealizadas.Add(tareaEncontrada);      // La sumamos a realizadas
                            tareasPendientes.Remove(tareaEncontrada);  // La quitamos de pendientes

                            Console.WriteLine($"\n¡Éxito! La tarea [{idBuscado}] fue movida a Realizadas.");
                        }
                        else
                        {
                            Console.WriteLine($"No se encontró ninguna tarea pendiente con el ID {idBuscado}.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("ID inválido. Debe ingresar un número entero.");
                    }
                }

                break;

            case 3:
                Console.WriteLine("\n--- BUSCAR TAREA PENDIENTE POR DESCRIPCIÓN ---");
    
                if (tareasPendientes.Count == 0)
                {
                    Console.WriteLine("No hay tareas pendientes en las cuales buscar.");
                }
                else
                {
                    Console.Write("Ingrese la palabra clave o descripción a buscar: ");
                    string palabraBuscada = Console.ReadLine()!.ToLower(); // Convertimos a minúscula para comparar parejo

                    Console.WriteLine($"\nResultados para la búsqueda: '{palabraBuscada}'");
                    Console.WriteLine("------------------------------------------------");
        
                    bool seEncontroAlgo = false;

                    // Recorremos las pendientes buscando coincidencias
                    foreach (Tarea t in tareasPendientes)
                    {
                        // Si la descripción de la tarea (en minúscula) contiene la palabra buscada
                        if (t.Descripcion.ToLower().Contains(palabraBuscada))
                        {
                            t.MostrarTarea();
                            seEncontroAlgo = true;
                        }
                    }

                    if (!seEncontroAlgo)
                    {
                        Console.WriteLine("No se encontraron tareas pendientes que coincidan con la búsqueda.");
                    }
                }

                break;

            case 4:
                Console.WriteLine("\n¡Gracias por usar el módulo ToDo! Saliendo...");
                break;

            default:
                Console.WriteLine("Opción inválida. Por favor, elija un número del 1 al 4.");
                break;
        }
    }
    else
    {
        Console.WriteLine("Entrada inválida. Debe ingresar un número entero.");
    }

} while (opcionMenu != 4);