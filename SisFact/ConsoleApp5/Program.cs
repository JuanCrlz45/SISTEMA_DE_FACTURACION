using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practicat1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int client = 0;
            string nomProd;
            double prec;

            Console.WriteLine("   ====Sistema de Facturación====   ");

            // 1.0 ingresar datos
            Console.Write("Ingrese el nombre del producto: ");
            nomProd = Console.ReadLine();

            Console.Write("Ingrese el precio base: ");
            prec = Double.Parse(Console.ReadLine());

            Console.WriteLine("Tipo de cliente: 1=Frecuente, 2=Nuevo, 3=Corporativo: ");
            Console.Write("Ingrese el tipo de cliente: ");
            client = int.Parse(Console.ReadLine());

            double desc = 0;
            double igv = 0.18;

            //2. Aplicar descuento segun tipo de cliente
            switch (client)
            {
                case 1://CLIENTE FRECUENTE
                    desc = 0.10; // 10% descuento
                    break;
                case 2://CLIENTE NUEVO
                    desc = 0.00; // 5% descuento
                    break;
                case 3://CLIENTE CORPORATIVO
                    desc = 0.15; // 15% descuento
                    break;
                default://ERROR
                    Console.WriteLine("ERROR: Tipo de cliente no válido.");
                    return;// Salir del programa
            }

            //3. Proceso de calculo
            double montoDescuento = prec * desc; //Descuento aplicado
            double precioConDescuento = prec - montoDescuento; //Precio con descuento
            double montoIGV = precioConDescuento * igv; //IGV 18%
            double montoFinal = precioConDescuento + montoIGV; //Monto final a pagar

            //4. Mostrar resultados
            Console.WriteLine("\n=====DETALLE DE FACTURACIÓN=====");
            Console.WriteLine("Producto: " + nomProd);
            Console.WriteLine("Precio base: S/." + prec.ToString("F2"));
            Console.WriteLine("Descuento aplicado: S/." + montoDescuento.ToString("F2"));
            Console.WriteLine("Precio con descuento: S/." + precioConDescuento.ToString("F2"));
            Console.WriteLine("IGV (18%): S/." + montoIGV.ToString("F2"));
            Console.WriteLine("Monto final a pagar: S/." + montoFinal.ToString("F2"));


            Console.WriteLine("\n==Presione cualquier tecla para salir==");
            Console.ReadKey();




        }
    }
}
