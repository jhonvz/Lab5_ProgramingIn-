using System;

namespace tarea_lab5_1137521
{
    class Program
    {
        static void Main(string[] args)
        {
            int menu = 0;
            operaciones op = new operaciones();
            Console.WriteLine("seleccion de problema");
            Console.WriteLine("1. problema 1");
            Console.WriteLine("2. problema 2");
            Console.WriteLine("ingrese el numero del problema al que desea ingresar");
            try
            {
                menu = Convert.ToInt32(Console.ReadLine());

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: el valor ingresado no es valido");
                Console.ReadKey();
            }


            switch (menu)
            {
                case 1:      op.descuento();
            break;

                case 2: op.zodiaco();

                    break;
                default:
                    Console.WriteLine("Error: el valor ingresado debe ser 1 0 2");
                    break; 
            }
        }

        class operaciones
        {


            public void descuento()
            {
                double monto = 0;
                double c = 0;
                Console.WriteLine("escriba el monto de  compra");
                try
                {
                    monto = Convert.ToDouble(Console.ReadLine());
                    if (monto < 500)
                    {
                        c = 0;
                    }
                    if (monto > 500)
                    {
                        c = 0.05;

                    }
                    if (monto >= 1000)
                    {
                        c = 0.1;
                    }
                    else if (monto >= 5000)
                    {
                        c = 0.15;
                    }

                    if (monto >= 15000)
                    {
                        c = 0.25;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: el monto ingresado no es valido");
                    Console.ReadKey();
                }
                monto = monto - (monto * c);
                Console.WriteLine("el monto total despues de aplicar el descuento es de: " + monto);
                Console.ReadKey();
            }

            public void zodiaco()
            {
                int dia = 0;
                string mes = "";
            
                Console.WriteLine("¿Cual es el ames de su nacimiento? (sin mayusculas)");
                mes = Console.ReadLine();
                Console.WriteLine("¿Cual es el dia de su nacimiento?");
                dia = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Su fecha de nacimiento es: " + dia + " " + mes );


                switch (mes)
                {
                    case "enero":
                        if (dia >= 20)
                            Console.WriteLine("su signo del zodiaco es: Acuario");
                        else
                            Console.WriteLine("su signo del zodiaco es: capricornio");
                        break;
                    case "febrero":
                        if (dia >= 19)
                            Console.WriteLine("su signo del zodiaco es: picis");
                        else
                            Console.WriteLine("su signo del zodiaco es: acuario");
                        break;
                    case "marzo":
                        if (dia >= 21)
                            Console.WriteLine("su signo del zodiaco es: Aries");
                        else
                            Console.WriteLine("su signo del zodiaco es: picis");
                        break;
                    case "abril":
                        if (dia >= 20)
                            Console.WriteLine("su signo del zodiaco es: tauro");
                        else
                            Console.WriteLine("su signo del zodiaco es: aries");
                        break;
                    case "mayo":
                        if (dia >= 21)
                            Console.WriteLine("su signo del zodiaco es: geminis");
                        else
                            Console.WriteLine("su signo del zodiaco es: tauros");
                        break;
                    case "junio":
                        if (dia >= 21)
                            Console.WriteLine("su signo del zodiaco es: cancer");
                        else
                            Console.WriteLine("su signo del zodiaco es: geminis");
                        break;
                    case "julio":
                        if (dia >= 23)
                            Console.WriteLine("su signo del zodiaco es: leo");
                        else
                            Console.WriteLine("su signo del zodiaco es: cancer");
                        break;
                    case "agosto":
                        if (dia >= 23)
                            Console.WriteLine("su signo del zodiaco es: virgo");
                        else
                            Console.WriteLine("su signo del zodiaco es: leo");
                        break;
                    case "septiembre":
                        if (dia >= 23)
                            Console.WriteLine("su signo del zodiaco es: libra");
                        else
                            Console.WriteLine("su signo del zodiaco es: virgo");
                        break;
                    case "octubre":
                        if (dia >= 23)
                            Console.WriteLine("su signo del zodiaco es: escorpio");
                        else
                            Console.WriteLine("su signo del zodiaco es: libra");
                        break;
                    case "noviembre":
                        if (dia >= 22)
                            Console.WriteLine("su signo del zodiaco es: sagitario");
                        else
                            Console.WriteLine("su signo del zodiaco es: escorpio");
                        break;
                    case "diciembre":
                        if (dia >= 22)
                            Console.WriteLine("su signo del zodiaco es: capricornio");
                        else
                            Console.WriteLine("su signo del zodiaco es: sagitario");
                        break;
                }
                Console.ReadKey();
            }
        }
    }
}