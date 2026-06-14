using System;

// Vector para guardar los nombres de los empleados
string[] empleados = new string[5];

// Vector para guardar los nombres de los libros
string[] libros = new string[5];

// Matriz para guardar los préstamos
// Columna 0 = empleado, columna 1 = libro, columna 2 = estado
int[,] prestamos = new int[50, 3];

// // Contador para saber cuántos préstamos se han registrado
int contador = 0;

// Cargar los empleados en el vector
empleados[0] = "Maria";
empleados[1] = "Juan";
empleados[2] = "Jesus";
empleados[3] = "Sara";
empleados[4] = "David";

// Cargar los libros en el vector
libros[0] = "Drácula";
libros[1] = "Frankenstein";
libros[2] = "El Principito";
libros[3] = "La Metamorfosis";
libros[4] = "El Resplandor";

// Función para registrar un préstamo
void registrarPrestamo()
{
    // Variables donde se guardan las opciones elegidas por el usuario
    int empleado;
    int libro;
    int estado;

    Console.WriteLine("\n=== Registrar Prestamo ===");

    // Muestra la lista de empleados
    Console.WriteLine("Seleccione un empleado");
    Console.WriteLine("1 - Maria");
    Console.WriteLine("2 - Juan");
    Console.WriteLine("3 - Jesus");
    Console.WriteLine("4 - Sara");
    Console.WriteLine("5 - David");
    empleado = int.Parse(Console.ReadLine());
    empleado = empleado - 1;

    // Valida que el empleado esté dentro del rango permitido
    if (empleado < 0)
    {
        Console.WriteLine("Empleado no valido");
        return;
    }
    else
    {
        if (empleado > 4)
        {
            Console.WriteLine("Empleado no valido");
            return;
        }
    }

    // Muestra la lista de libros
    Console.WriteLine("Seleccione un libro: ");
    Console.WriteLine("1 - Dracula");
    Console.WriteLine("2 - Frankenstein");
    Console.WriteLine("3 - El Principito");
    Console.WriteLine("4 - La Metamorfosis");
    Console.WriteLine("5 - El Resplandor");
    libro = int.Parse(Console.ReadLine());
    libro = libro - 1;

    // Valida que el libro esté dentro del rango permitido
    if (libro < 0)
    {
        Console.WriteLine("Libro no valido");
        return;
    }
    else
    {
        if (libro > 4)
        {
            Console.WriteLine("Libro no valido");
            return;
        }
    }

    // Solicita el estado del préstamo
    Console.WriteLine("Estado del prestamo: ");
    Console.WriteLine("1 - Activo");
    Console.WriteLine("2 - Finalizado");
    estado = int.Parse(Console.ReadLine());

    // Validar que el estado sea 1 o 2
    if (estado < 1)
    {
        Console.WriteLine("Estado no valido");
        return;
    }
    else
    {
        if (estado > 2)
        {
            Console.WriteLine("Estado no valido");
            return;
        }
    }

    // Se guarda el préstamo en la matriz usando la fila indicada por el contador
    prestamos[contador, 0] = empleado;
    prestamos[contador, 1] = libro;
    prestamos[contador, 2] = estado;

    // Se aumenta el contador para que el siguiente préstamo se guarde en otra fila
    contador++;

    Console.WriteLine("Prestamo registrado correctamente.");
}

// Función para mostrar los préstamos registrados
void mostrarPrestamos()
{
    Console.WriteLine("\n=== Prestamos Registrados ===");

    // Si no hay préstamos, se muestra un mensaje
    if (contador == 0)
    {
        Console.WriteLine("No hay prestamos registrados.");
    }
    else
    {
        // Se recorren solo las filas que tienen préstamos registrados
        for (int i = 0; i < contador; i++)
        {
            // Se toman los datos guardados en la matriz
            int empleadoGuardado = prestamos[i, 0];
            int libroGuardado = prestamos[i, 1];
            int estado = prestamos[i, 2];

            // Se muestran los datos usando los vectores empleados y libros
            Console.WriteLine("Prestamo #" + (i + 1));
            Console.WriteLine("Empleado: " + empleados[empleadoGuardado]);
            Console.WriteLine("Libro: " + libros[libroGuardado]);

            if (estado == 1)
            {
                Console.WriteLine("Estado: Activo");
            }
            else
            {
                Console.WriteLine("Estado: Finalizado");
            }

            Console.WriteLine("----------------------");
        }
    }
}

// Función principal del menú
void menu()
{
    int opcion = 0;

    do
    {
        Console.WriteLine("\n===== BIBLIOTECA SOLIDARISTA =====");
        Console.WriteLine("1. Registrar préstamo");
        Console.WriteLine("2. Mostrar préstamos registrados");
        Console.WriteLine("3. Salir");
        Console.Write("Seleccione una opción: ");

        int.TryParse(Console.ReadLine(), out opcion);

        if (opcion == 1)
        {
            registrarPrestamo();
        }
        else if (opcion == 2)
        {
            mostrarPrestamos();
        }
        else if (opcion == 3)
        {
            Console.WriteLine("Saliendo del programa...");
        }
        else
        {
            Console.WriteLine("Opción no válida. Intente nuevamente.");
        }

    } while (opcion != 3);
}

// Se llama al menú para iniciar el programa
menu();