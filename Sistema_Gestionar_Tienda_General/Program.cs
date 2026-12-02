using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Gestionar_Tienda_General
{
    internal class Program
    {
        static int Productos_Maximo = 1000;
        static int Productos_Actuales = 0;
        static string[] Productos = new string[Productos_Maximo];
        static string[] Nombres = new string[Productos_Maximo];
        static string[] Cantidades = new string[Productos_Maximo];
        static string[] Precios = new string[Productos_Maximo];
        static string[] Almacenamiento = new string[Productos_Maximo];
        static string[] Descripciones = new string[Productos_Maximo];
        static string[] Categorias = new string[Productos_Maximo];
        static string[] Registro_de_Ventas = new string[Productos_Maximo];

        // ==========================================
        // VARIABLES PARA GESTIONAR INGREDIENTES
        // ==========================================

        static int Ingredientes_Maximo = 1000;
        static int Ingredientes_Actuales = 0;

        static string[] Nombres_Ingredientes = new string[Ingredientes_Maximo];
        static double[] Cantidades_Ingredientes = new double[Ingredientes_Maximo];
        static double[] Precios_Ingredientes = new double[Ingredientes_Maximo];
        static string[] Categorias_Ingredientes = new string[Ingredientes_Maximo];
        static string[] Unidades_Ingredientes = new string[Ingredientes_Maximo];
        static bool[] Estado_Ingredientes = new bool[Ingredientes_Maximo];

        // Ruta del archivo de ingredientes

        static string Archivo_Ingredientes = Path.Combine(
            "Registro_General_De_Tienda",
            "Registro_de_Ingredientes",
            "Ingredientes.txt");

        static string Carpeta = "Registro_General_De_Tienda";
        static void Main(string[] args)

        {
            string Contraseña = "";
            int intentos = 0;

            while (Contraseña != "1234" && intentos < 3)
            {
                Console.Clear();
                Console.WriteLine("Hola Usuario, estas en el sistema de gestión de tienda, antes que pueda ingresar a todos las funciones que te provee este sisntema primero necesito estar seguroque seas el administrador.");
                Console.WriteLine();
                Console.WriteLine("--------> Por medidas de seguridad, Por favor ingrese la contraseña <--------");
                Console.Write("--------> ingrese la contraseña: ");
                Contraseña = Console.ReadLine();
                intentos++;

                if (Contraseña != "1234")
                {
                    Console.Clear();
                    Console.WriteLine();
                    Console.WriteLine("--------> Contraseña incorrecta, intente nuevamente <--------");
                    Console.WriteLine();
                }
            }

            if (Contraseña == "1234")
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("--------> Contraseña correcta, bienvenido al sistema <--------");
                Console.WriteLine();
            }
            else
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("--------> Ha excedido el número de intentos, el sistema se cerrará <--------");
                Console.WriteLine();
                return;
            }

            Directory.CreateDirectory(Carpeta);
            Directory.CreateDirectory(Path.Combine(Carpeta, "Registro_de_Ingredientes"));
            Directory.CreateDirectory(Path.Combine(Carpeta, "Registro_de_Ventas"));
            Directory.CreateDirectory(Path.Combine(Carpeta, "Registro_de_Productos"));
            Directory.CreateDirectory(Path.Combine(Carpeta, "Registro_de_Almacenamiento"));
            Directory.CreateDirectory(Path.Combine(Carpeta, "Registro_de_Pedidos"));
            Directory.CreateDirectory(Path.Combine(Carpeta, "Registro_de_Seguimiento"));
            Cargar_Ingredientes();

            //Sub menu de opciones para gestionar pedidos generales
            //Console.WriteLine("1. Registrar Pedido");
            //Console.WriteLine("2. Anular Pedido");
            //Console.Writeline("3. Modificar Pedido");
            //Console.WriteLine("4. Mostrar Pedidos");


            //Sub menu de opciones para gestionar productos generales
            //Console.WriteLine("1. Agregar Producto");
            //Console.WriteLine("2. Actualizar Producto");
            //Console.WriteLine("3. Modificar Producto");
            //Console.WriteLine("4. Inhabilitar Producto");
            //Console.WriteLine("5. Listado General de Productos");

            //Sub menu de opciones para gestionar ventas generales
            //Console.WriteLine("1. Registrar Venta "Confirmar Pedido");
            //Console.WriteLine("2. Listado General de Ventas");
            //Console.WriteLine("3. Inhabilitar Venta");
            //Console.WriteLine("4. Ventas Realizadas el dia de hoy y ganacias");

            //Sub menu de opciones para gestionar seguimiento generales
            //Console.WriteLine("1. Seguimiento de Pedidos");
            //Console.WriteLine("2. Seguimiento de Productos");
            //Console.WriteLine("3. Seguimiento de Ventas");
            //Console.WriteLine("4. Seguimiento de Almacenamiento");


            int Opcion = 0;
            Console.WriteLine();
            Console.Write("Seleccione una de las opciónes que se le presentan:");
            Console.WriteLine();
            while (Opcion != 6)
            {
                Console.WriteLine();
                Console.WriteLine("-----> MENÚ PRINCIPAL <-----"); 
                Console.WriteLine("1. Gestionar Pedidos Generales");
                Console.WriteLine("2. Gestionar Productos Generales");
                Console.WriteLine("3. Gestionar Ventas Generales");
                Console.WriteLine("4. Gestionar seguimiento Generales");
                Console.WriteLine("5. Gestionar Ingredientes Generales");
                Console.WriteLine("6. Salir");
                string Entrada = Console.ReadLine() ?? "";

                if (!int.TryParse(Entrada, out Opcion))
                {
                    Console.Clear();
                    Console.WriteLine("Ingrese un numero valido.");
                    continue;
                }
                switch (Opcion)
                {
                    case 1:
                        Console.Clear();
                        Gestionar_Pedidos_Generales();
                        break;
                    case 2:
                        Console.Clear();
                        Gestionar_Productos_Generales();
                        break;
                    case 3:
                        Console.Clear();
                        Gestionar_Ventas_Generales();
                        break;
                    case 4:
                        Console.Clear();
                        Gestionar_Seguimiento_Generales();
                        break;
                    case 5:
                        Console.Clear(); ;
                        Gestionar_Ingredientes_Generales();
                        break;
                    case 6:
                        Console.Clear();
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida, intente nuevamente.");
                        break;
                }

            }
        }
        static public void Gestionar_Pedidos_Generales()
        {
            Console.WriteLine("-----> Gestionar Pedidos Generales <-----");
            // Implementación de la gestión de pedidos generales 

        }
        static public void Gestionar_Productos_Generales()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("========== GESTIONAR PRODUCTOS GENERALES ==========");
                Console.WriteLine();
                Console.WriteLine("1. Agregar Producto");
                Console.WriteLine("2. Actualizar Producto");
                Console.WriteLine("3. Modificar Producto");
                Console.WriteLine("4. Inhabilitar Producto");
                Console.WriteLine("5. Listado General de Productos");
                Console.WriteLine("6. Buscar Producto");
                Console.WriteLine("7. Eliminar Producto");
                Console.WriteLine("8. Regresar al Menú Principal");
                Console.WriteLine();

                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        Agregar_Producto();
                        break;

                    case 2:
                        Actualizar_Producto();
                        break;

                    case 3:
                        Modificar_Producto();
                        break;

                    case 4:
                        Inhabilitar_Producto();
                        break;

                    case 5:
                        Listar_Productos();
                        break;

                    case 6:
                        Buscar_Producto();
                        break;

                    case 7:
                        Eliminar_Producto();
                        break;

                    case 8:
                        Console.WriteLine();
                        Console.WriteLine("Regresando al menú principal...");
                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Opción no válida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 8);
        }
        static string Archivo_Productos = Path.Combine(
        "Registro_General_De_Tienda",
        "Registro_de_Productos",
        "Productos.txt");

        static public void Gestionar_Ventas_Generales()
        {
            Console.WriteLine("-----> Gestionar Ventas Generales <-----");
            // Implementación de la gestión de ventas generales
        }
        static public void Gestionar_Seguimiento_Generales()
        {
            Console.WriteLine("-----> Gestionar Seguimiento Generales <-----");
            // Implementación de la gestión de seguimiento generales
        }
        static public void Gestionar_Ingredientes_Generales()
        {
            int Opcion_Ingredientes = 0;

            while (Opcion_Ingredientes != 8)
            {
                Console.Clear();

                Console.WriteLine("-----> GESTIONAR INGREDIENTES GENERALES <-----");
                Console.WriteLine();
                Console.WriteLine("1. Agregar Ingrediente");
                Console.WriteLine("2. Actualizar Ingrediente");
                Console.WriteLine("3. Modificar Ingrediente");
                Console.WriteLine("4. Inhabilitar Ingrediente");
                Console.WriteLine("5. Listado General de Ingredientes");
                Console.WriteLine("6. Buscar Ingrediente");
                Console.WriteLine("7. Eliminar Ingrediente");
                Console.WriteLine("8. Regresar al Menú Principal");
                Console.WriteLine();

                Console.Write("Seleccione una opción: ");

                string Entrada = Console.ReadLine() ?? "";

                if (!int.TryParse(Entrada, out Opcion_Ingredientes))
                {
                    Console.WriteLine("Ingrese un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (Opcion_Ingredientes)
                {
                    case 1:
                        Console.Clear();
                        Agregar_Ingrediente();
                        break;

                    case 2:
                        Console.Clear();
                        Actualizar_Ingrediente();
                        break;

                    case 3:
                        Console.Clear();
                        Modificar_Ingrediente();
                        break;

                    case 4:
                        Console.Clear();
                        Inhabilitar_Ingrediente();
                        break;

                    case 5:
                        Console.Clear();
                        Listar_Ingredientes();
                        break;

                    case 6:
                        Console.Clear();
                        Buscar_Ingrediente();
                        break;

                    case 7:
                        Console.Clear();
                        Eliminar_Ingrediente();
                        break;

                    case 8:
                        Console.WriteLine("Regresando al menú principal...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void Agregar_Ingrediente()
        {
            Console.Clear();
            Console.WriteLine("--------> AGREGAR INGREDIENTE <--------");
            Console.WriteLine();

            if (Ingredientes_Actuales >= Ingredientes_Maximo)
            {
                Console.WriteLine("No se pueden registrar más ingredientes.");
                return;
            }

            Console.Write("Ingrese el nombre del ingrediente: ");
            string nombre = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            Console.Write("Ingrese la cantidad disponible: ");
            if (!double.TryParse(Console.ReadLine(), out double cantidad) || cantidad < 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            Console.Write("Ingrese el precio de compra: ");
            if (!double.TryParse(Console.ReadLine(), out double precio) || precio < 0)
            {
                Console.WriteLine("Precio inválido.");
                return;
            }

            Console.Write("Ingrese la categoría: ");
            string categoria = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(categoria))
            {
                Console.WriteLine("La categoría no puede estar vacía.");
                return;
            }

            Console.Write("Ingrese la unidad de medida (kg, litros, unidades, etc.): ");
            string unidad = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(unidad))
            {
                Console.WriteLine("La unidad no puede estar vacía.");
                return;
            }

            int posicion = Ingredientes_Actuales;

            Nombres_Ingredientes[posicion] = nombre;
            Cantidades_Ingredientes[posicion] = cantidad;
            Precios_Ingredientes[posicion] = precio;
            Categorias_Ingredientes[posicion] = categoria;
            Unidades_Ingredientes[posicion] = unidad;
            Estado_Ingredientes[posicion] = true;

            Ingredientes_Actuales++;

            Guardar_Ingredientes();

            Console.WriteLine();
            Console.WriteLine("Ingrediente registrado correctamente.");
        }

        static void Guardar_Ingredientes()
        {
            using (StreamWriter escritor = new StreamWriter(Archivo_Ingredientes))
            {
                for (int i = 0; i < Ingredientes_Actuales; i++)
                {
                    escritor.WriteLine(
                        $"{Nombres_Ingredientes[i]}|" +
                        $"{Cantidades_Ingredientes[i]}|" +
                        $"{Precios_Ingredientes[i]}|" +
                        $"{Categorias_Ingredientes[i]}|" +
                        $"{Unidades_Ingredientes[i]}|" +
                        $"{Estado_Ingredientes[i]}"
                    );
                }
            }
        }

        static void Cargar_Ingredientes()
        {
            if (!File.Exists(Archivo_Ingredientes))
            {
                return;
            }

            string[] lineas = File.ReadAllLines(Archivo_Ingredientes);

            Ingredientes_Actuales = 0;

            foreach (string linea in lineas)
            {
                if (Ingredientes_Actuales >= Ingredientes_Maximo)
                {
                    break;
                }

                string[] datos = linea.Split('|');

                if (datos.Length == 6)
                {
                    int posicion = Ingredientes_Actuales;

                    if (double.TryParse(datos[1], out double cantidad) &&
                        double.TryParse(datos[2], out double precio) &&
                        bool.TryParse(datos[5], out bool estado))
                    {
                        Nombres_Ingredientes[posicion] = datos[0];
                        Cantidades_Ingredientes[posicion] = cantidad;
                        Precios_Ingredientes[posicion] = precio;
                        Categorias_Ingredientes[posicion] = datos[3];
                        Unidades_Ingredientes[posicion] = datos[4];
                        Estado_Ingredientes[posicion] = estado;

                        Ingredientes_Actuales++;
                    }
                }
            }
        }

        static void Listar_Ingredientes()
        {
            Console.Clear();

            Console.WriteLine("========== LISTADO GENERAL DE INGREDIENTES ==========");
            Console.WriteLine();

            if (Ingredientes_Actuales == 0)
            {
                Console.WriteLine("No existen ingredientes registrados.");
                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine(
                "{0,-5} {1,-20} {2,-12} {3,-12} {4,-15} {5,-12} {6,-10}",
                "N°", "NOMBRE", "CANTIDAD", "PRECIO", "CATEGORIA",
                "UNIDAD", "ESTADO");

            Console.WriteLine(new string('-', 100));

            for (int i = 0; i < Ingredientes_Actuales; i++)
            {
                Console.WriteLine(
                    "{0,-5} {1,-20} {2,-12} {3,-12} {4,-15} {5,-12} {6,-10}",
                    i + 1,
                    Nombres_Ingredientes[i],
                    Cantidades_Ingredientes[i],
                    "S/ " + Precios_Ingredientes[i].ToString("F2"),
                    Categorias_Ingredientes[i],
                    Unidades_Ingredientes[i],
                    Estado_Ingredientes[i] ? "Activo" : "Inactivo"
                );
            }

            Console.WriteLine(new string('-', 100));

            Console.WriteLine();
            Console.WriteLine("Total de ingredientes registrados: " + Ingredientes_Actuales);

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Buscar_Ingrediente()
        {
            Console.Clear();

            Console.WriteLine("========== BUSCAR INGREDIENTE ==========");
            Console.WriteLine();

            if (Ingredientes_Actuales == 0)
            {
                Console.WriteLine("No existen ingredientes registrados.");
                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre del ingrediente que desea buscar: ");
            string nombre_buscar = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nombre_buscar))
            {
                Console.WriteLine();
                Console.WriteLine("Debe ingresar un nombre válido.");
                Console.ReadKey();
                return;
            }

            bool encontrado = false;

            for (int i = 0; i < Ingredientes_Actuales; i++)
            {
                if (Nombres_Ingredientes[i].IndexOf(
                    nombre_buscar,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    encontrado = true;

                    Console.WriteLine();
                    Console.WriteLine("---------- INGREDIENTE ENCONTRADO ----------");
                    Console.WriteLine("Número: " + (i + 1));
                    Console.WriteLine("Nombre: " + Nombres_Ingredientes[i]);
                    Console.WriteLine("Cantidad disponible: " + Cantidades_Ingredientes[i]
                        + " " + Unidades_Ingredientes[i]);
                    Console.WriteLine("Precio de compra: S/ "
                        + Precios_Ingredientes[i].ToString("F2"));
                    Console.WriteLine("Categoría: " + Categorias_Ingredientes[i]);
                    Console.WriteLine("Unidad: " + Unidades_Ingredientes[i]);
                    Console.WriteLine("Estado: "
                        + (Estado_Ingredientes[i] ? "Activo" : "Inactivo"));
                    Console.WriteLine("--------------------------------------------");
                }
            }

            if (!encontrado)
            {
                Console.WriteLine();
                Console.WriteLine("No se encontró ningún ingrediente con ese nombre.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Actualizar_Ingrediente()
        {
            Console.Clear();

            Console.WriteLine("========== ACTUALIZAR INGREDIENTE ==========");
            Console.WriteLine();

            if (Ingredientes_Actuales == 0)
            {
                Console.WriteLine("No existen ingredientes registrados.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre del ingrediente: ");
            string nombre_buscar = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nombre_buscar))
            {
                Console.WriteLine("Debe ingresar un nombre válido.");
                Console.ReadKey();
                return;
            }

            int posicion = -1;

            for (int i = 0; i < Ingredientes_Actuales; i++)
            {
                if (Nombres_Ingredientes[i].Equals(
                    nombre_buscar,
                    StringComparison.OrdinalIgnoreCase)
                    && Estado_Ingredientes[i])
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine();
                Console.WriteLine("No se encontró un ingrediente activo con ese nombre.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("---------- DATOS ACTUALES ----------");
            Console.WriteLine("Nombre: " + Nombres_Ingredientes[posicion]);
            Console.WriteLine("Cantidad: " + Cantidades_Ingredientes[posicion]
                + " " + Unidades_Ingredientes[posicion]);
            Console.WriteLine("Precio: S/ " + Precios_Ingredientes[posicion].ToString("F2"));

            Console.WriteLine();
            Console.WriteLine("---------- NUEVOS DATOS ----------");

            Console.Write("Ingrese la nueva cantidad disponible: ");

            if (!double.TryParse(Console.ReadLine(), out double nueva_cantidad)
                || double.IsNaN(nueva_cantidad)
                || double.IsInfinity(nueva_cantidad)
                || nueva_cantidad < 0)
            {
                Console.WriteLine("Cantidad inválida.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nuevo precio de compra: ");

            if (!double.TryParse(Console.ReadLine(), out double nuevo_precio)
                || double.IsNaN(nuevo_precio)
                || double.IsInfinity(nuevo_precio)
                || nuevo_precio < 0)
            {
                Console.WriteLine("Precio inválido.");
                Console.ReadKey();
                return;
            }

            Nombres_Ingredientes[posicion] = Nombres_Ingredientes[posicion];
            Cantidades_Ingredientes[posicion] = nueva_cantidad;
            Precios_Ingredientes[posicion] = nuevo_precio;

            Guardar_Ingredientes();

            Console.WriteLine();
            Console.WriteLine("Ingrediente actualizado correctamente.");

            Console.WriteLine();
            Console.WriteLine("---------- DATOS ACTUALIZADOS ----------");
            Console.WriteLine("Nombre: " + Nombres_Ingredientes[posicion]);
            Console.WriteLine("Cantidad: " + Cantidades_Ingredientes[posicion]
                + " " + Unidades_Ingredientes[posicion]);
            Console.WriteLine("Precio: S/ " + Precios_Ingredientes[posicion].ToString("F2"));

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Modificar_Ingrediente()
        {
            Console.Clear();

            Console.WriteLine("========== MODIFICAR INGREDIENTE ==========");
            Console.WriteLine();

            if (Ingredientes_Actuales == 0)
            {
                Console.WriteLine("No existen ingredientes registrados.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre del ingrediente que desea modificar: ");
            string nombre_buscar = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nombre_buscar))
            {
                Console.WriteLine("Debe ingresar un nombre válido.");
                Console.ReadKey();
                return;
            }

            int posicion = -1;

            for (int i = 0; i < Ingredientes_Actuales; i++)
            {
                if (Nombres_Ingredientes[i].Equals(
                    nombre_buscar,
                    StringComparison.OrdinalIgnoreCase)
                    && Estado_Ingredientes[i])
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine();
                Console.WriteLine("No se encontró un ingrediente activo con ese nombre.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("---------- DATOS ACTUALES ----------");
            Console.WriteLine("Nombre: " + Nombres_Ingredientes[posicion]);
            Console.WriteLine("Categoría: " + Categorias_Ingredientes[posicion]);
            Console.WriteLine("Unidad: " + Unidades_Ingredientes[posicion]);

            Console.WriteLine();
            Console.WriteLine("---------- NUEVOS DATOS ----------");

            Console.Write("Ingrese el nuevo nombre: ");
            string nuevo_nombre = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nuevo_nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese la nueva categoría: ");
            string nueva_categoria = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nueva_categoria))
            {
                Console.WriteLine("La categoría no puede estar vacía.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese la nueva unidad de medida: ");
            string nueva_unidad = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nueva_unidad))
            {
                Console.WriteLine("La unidad no puede estar vacía.");
                Console.ReadKey();
                return;
            }

            Nombres_Ingredientes[posicion] = nuevo_nombre;
            Categorias_Ingredientes[posicion] = nueva_categoria;
            Unidades_Ingredientes[posicion] = nueva_unidad;

            Guardar_Ingredientes();

            Console.WriteLine();
            Console.WriteLine("Ingrediente modificado correctamente.");

            Console.WriteLine();
            Console.WriteLine("---------- DATOS MODIFICADOS ----------");
            Console.WriteLine("Nombre: " + Nombres_Ingredientes[posicion]);
            Console.WriteLine("Categoría: " + Categorias_Ingredientes[posicion]);
            Console.WriteLine("Unidad: " + Unidades_Ingredientes[posicion]);

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Inhabilitar_Ingrediente()
        {
            Console.Clear();

            Console.WriteLine("========== INHABILITAR INGREDIENTE ==========");
            Console.WriteLine();

            if (Ingredientes_Actuales == 0)
            {
                Console.WriteLine("No existen ingredientes registrados.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre del ingrediente que desea inhabilitar: ");
            string nombre_buscar = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nombre_buscar))
            {
                Console.WriteLine("Debe ingresar un nombre válido.");
                Console.ReadKey();
                return;
            }

            int posicion = -1;

            for (int i = 0; i < Ingredientes_Actuales; i++)
            {
                if (Nombres_Ingredientes[i].Equals(
                    nombre_buscar,
                    StringComparison.OrdinalIgnoreCase))
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine();
                Console.WriteLine("No se encontró el ingrediente.");
                Console.ReadKey();
                return;
            }

            if (!Estado_Ingredientes[posicion])
            {
                Console.WriteLine();
                Console.WriteLine("Este ingrediente ya se encuentra inhabilitado.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("---------- DATOS DEL INGREDIENTE ----------");
            Console.WriteLine("Nombre: " + Nombres_Ingredientes[posicion]);
            Console.WriteLine("Cantidad: " + Cantidades_Ingredientes[posicion]
                + " " + Unidades_Ingredientes[posicion]);
            Console.WriteLine("Precio: S/ "
                + Precios_Ingredientes[posicion].ToString("F2"));
            Console.WriteLine("Categoría: " + Categorias_Ingredientes[posicion]);

            Console.WriteLine();
            Console.Write("¿Está seguro de inhabilitar este ingrediente? (S/N): ");

            string respuesta = Console.ReadLine() ?? "";

            if (respuesta.Equals("S", StringComparison.OrdinalIgnoreCase))
            {
                Estado_Ingredientes[posicion] = false;

                Guardar_Ingredientes();

                Console.WriteLine();
                Console.WriteLine("Ingrediente inhabilitado correctamente.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Operación cancelada. No se realizaron cambios.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void Eliminar_Ingrediente()
        {
            Console.Clear();

            Console.WriteLine("========== ELIMINAR INGREDIENTE ==========");
            Console.WriteLine();

            if (Ingredientes_Actuales == 0)
            {
                Console.WriteLine("No existen ingredientes registrados.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre del ingrediente que desea eliminar: ");
            string nombre_buscar = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(nombre_buscar))
            {
                Console.WriteLine("Debe ingresar un nombre válido.");
                Console.ReadKey();
                return;
            }

            int posicion = -1;

            for (int i = 0; i < Ingredientes_Actuales; i++)
            {
                if (Nombres_Ingredientes[i].Equals(
                    nombre_buscar,
                    StringComparison.OrdinalIgnoreCase))
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine();
                Console.WriteLine("No se encontró el ingrediente.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("---------- DATOS DEL INGREDIENTE ----------");
            Console.WriteLine("Nombre: " + Nombres_Ingredientes[posicion]);
            Console.WriteLine("Cantidad: " + Cantidades_Ingredientes[posicion]
                + " " + Unidades_Ingredientes[posicion]);
            Console.WriteLine("Precio: S/ "
                + Precios_Ingredientes[posicion].ToString("F2"));
            Console.WriteLine("Categoría: " + Categorias_Ingredientes[posicion]);
            Console.WriteLine("Estado: "
                + (Estado_Ingredientes[posicion] ? "Activo" : "Inactivo"));

            Console.WriteLine();
            Console.Write("¿Está seguro de eliminar definitivamente este ingrediente? (S/N): ");

            string respuesta = Console.ReadLine() ?? "";

            if (respuesta.Equals("S", StringComparison.OrdinalIgnoreCase))
            {
                // Desplazar los registros posteriores una posición hacia atrás.
                for (int i = posicion; i < Ingredientes_Actuales - 1; i++)
                {
                    Nombres_Ingredientes[i] = Nombres_Ingredientes[i + 1];
                    Cantidades_Ingredientes[i] = Cantidades_Ingredientes[i + 1];
                    Precios_Ingredientes[i] = Precios_Ingredientes[i + 1];
                    Categorias_Ingredientes[i] = Categorias_Ingredientes[i + 1];
                    Unidades_Ingredientes[i] = Unidades_Ingredientes[i + 1];
                    Estado_Ingredientes[i] = Estado_Ingredientes[i + 1];
                }

                // Limpiar la última posición utilizada.
                int ultima_posicion = Ingredientes_Actuales - 1;

                Nombres_Ingredientes[ultima_posicion] = "";
                Cantidades_Ingredientes[ultima_posicion] = 0;
                Precios_Ingredientes[ultima_posicion] = 0;
                Categorias_Ingredientes[ultima_posicion] = "";
                Unidades_Ingredientes[ultima_posicion] = "";
                Estado_Ingredientes[ultima_posicion] = false;

                Ingredientes_Actuales--;

                Guardar_Ingredientes();

                Console.WriteLine();
                Console.WriteLine("Ingrediente eliminado correctamente.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Operación cancelada. No se realizaron cambios.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }



    }
}
