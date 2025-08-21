// using System;

// class Program
// {
//     static void Main()
//     {
//         Console.Write("Ingrese su nombre: ");
//         string nombre = Console.ReadLine();

//         Console.Write("Ingrese su edad: ");
//         int edad = int.Parse(Console.ReadLine());

//         Console.Write("Ingrese su peso (kg): ");
//         double peso = double.Parse(Console.ReadLine());

//         Console.Write("Ingrese su altura (m): ");
//         double altura = double.Parse(Console.ReadLine());

//         double imc = CalcularIMC(peso, altura);
//         Console.WriteLine($"\n{nombre}, tu IMC es: {imc:F2}");

//         Console.Write("\nIngrese una cantidad en pesos colombianos (COP): ");
//         double cop = double.Parse(Console.ReadLine());

//         ConvertirCOP(nombre, cop);
//     }

//     /// <summary>
//     /// Calcula el IMC usando la fórmula peso / (altura^2)
//     /// </summary>
//     static double CalcularIMC(double peso, double altura)
//     {
//         return peso / (altura * altura);
//     }

//     /// <summary>
//     /// Convierte COP a USD, EUR y JPY e imprime los resultados
//     /// </summary>
//     static void ConvertirCOP(string nombre, double cop)
//     {
//         double tasaUSD = 4000;
//         double tasaEUR = 4400;
//         double tasaJPY = 27;

//         double usd = cop / tasaUSD;
//         double eur = cop / tasaEUR;
//         double jpy = cop / tasaJPY;

//         Console.WriteLine($"\n{nombre}, {cop} COP equivalen a:");
//         Console.WriteLine($"- USD: {usd:F2}");
//         Console.WriteLine($"- EUR: {eur:F2}");
//         Console.WriteLine($"- JPY: {jpy:F2}");
//     }
// }

// See https://aka.ms/new-console-template for more information

// using Microsoft.VisualBasic;

// Console.WriteLine("SECCION 1: PROGRAMACION ESTRUCTURADA");

//programacion estructurada 

//las variables se crean especifiqando el tipo de dato

// //ejemplo de variable
// string nombre = "Juan";
// Console.WriteLine("Hola " + nombre);

// int edad = 25;
// Console.WriteLine("Edad: " + edad);

// //datos primitivos

// //int es para numeros enteros
// //rango de -2147483648 a 2147483647
// int numero = 10;
// Console.WriteLine("Numero: " + numero);

// //uint es para numeros enteros sin signo
// uint numeroEnteroSinSigno = 4000000000; //rango de 0 a 4294967295
// Console.WriteLine("Numero entero sin signo: " + numeroEnteroSinSigno);


// //sbyte es para numeros enteros pequeños
// sbyte numeroPequeno = -100; //rango de -128 a 127
// Console.WriteLine("Numero pequeño: " + numeroPequeno);

//byte es para numeros enteros pequeños sin signo
// byte numeroSinSigno = 200; //rango de 0 a 255   
// Console.WriteLine("Numero sin signo: " + numeroSinSigno);

//short es para numeros enteros medianos
// short numeroMediano = -30000; //rango de -32768 a 32767
// Console.WriteLine("Numero mediano: " + numeroMediano);

// ushort numeroMedianoSinSigno = 60000; //rango de 0 a 65535
// Console.WriteLine("Numero mediano sin signo: " + numeroMedianoSinSigno);

//long es para numeros enteros grandes
// long numeroGrandeEntero = 9223372036854775807; //rango de -9223372036854775808 a 9223372036854775807
// Console.WriteLine("Numero grande entero: " + numeroGrandeEntero);

//ulong es para numeros enteros grandes sin signo
// ulong numeroGrandeEnteroSinSigno = 18446744073709551615; //rango de 0 a 18446744073709551615
// Console.WriteLine("Numero grande entero sin signo: " + numeroGrandeEnteroSinSigno);

//datos de texto
//string es para cadenas de texto
//rango de 0 a 2^31-1 caracteres
// string texto = "Hola Mundo";
// Console.WriteLine("Texto: " + texto);

//datos booleanos
// bool esVerdadero = true; //verdadero o falso
// Console.WriteLine("Es verdadero: " + esVerdadero);

// char letra = 'A';
// Console.WriteLine("Letra: " + letra);

//datos flotantes y decimales
// float decimalNumero = 10.5f;
// Console.WriteLine("Numero decimal: " + decimalNumero);

// double numeroGrande = 1000000.99;
// Console.WriteLine("Numero grande: " + numeroGrande);

// decimal numeroDecimal = 1000.50m;
// Console.WriteLine("Numero decimal con alta precision: " + numeroDecimal);

//la diferencia entre float, double y decimal es la precision y el rango de valores que pueden almacenar. 
//float es menos preciso que double, y decimal es el mas preciso de los tres, ideal para valores monetarios.


//tipos de datos de fechas y horas
// DateTime fechaActual = DateTime.Now;
// Console.WriteLine("Fecha y hora actual: " + fechaActual);
//(esto se declara tipo objeto DateTime por que DateTime lo define el framework de .NET como un tipo de dato especial para manejar fechas y horas)

// DateOnly fechaSolo = DateOnly.FromDateTime(DateTime.Now);
// Console.WriteLine("Fecha actual sin hora: " + fechaSolo);
//esto lo que hace es solo mostrar la fecha sin la hora, es util cuando solo necesitas trabajar con fechas sin preocuparte por la hora.

// TimeOnly horaActual = TimeOnly.FromDateTime(DateTime.Now);
// Console.WriteLine("Hora actual sin fecha: " + horaActual);
//esto lo que hace es solo mostrar la hora sin la fecha, es util cuando solo necesitas trabajar con horas sin preocuparte por la fecha.


// operaciones con variables
//suma
// int a = 5;
// int b = 10;
// int suma = a + b; //suma de dos enteros 
// Console.WriteLine("Suma: " + suma);

//conversion de tipos
//pasar un tipo de dato a otro
// int numeroEntero = 20;
// double numeroDecimalConvertido = Convert.ToDouble(numeroEntero); //convertir int a double
// Console.WriteLine("Numero entero convertido a decimal: " + numeroDecimalConvertido);

//string a int
// string numeroComoTexto = "30";
// int numeroConvertido = Convert.ToInt32(numeroComoTexto); //convertir string a int
// Console.WriteLine("Numero convertido de texto a entero: " + numeroConvertido);

//para pedir datos al usuario
// Console.WriteLine("Ingrese su nombre:");
// string nombreUsuario = Console.ReadLine(); //lee una linea de texto ingresada por el usuario
// Console.WriteLine("Hola " + nombreUsuario + ", Bienvenido.");

//para pedir un numero al usuario (mas larga)
// Console.WriteLine("Ingrese su edad:");
// string edadComoTexto = Console.ReadLine(); //lee una linea de texto ingresada por el usuario
// int edadUsuario = Convert.ToInt32(edadComoTexto); //convierte el texto a entero
// Console.WriteLine("Tu edad es: " + edadUsuario);

//otra forma de pedir un numero al usuario (con convert)
// Console.Write("Ingrese su edad: ");
// int edadUsuario1 = Convert.ToInt32(Console.ReadLine()); //lee una linea de texto y la convierte a entero
// Console.WriteLine("Tu edad es: " + edadUsuario1);

//otra forma de pedir un numero al usuario (con parse)
// Console.Write("Ingrese su edad: ");
// int edadUsuario2 = int.Parse(Console.ReadLine()); //lee una linea de texto y la convierte a entero
// Console.WriteLine("Tu edad es: " + edadUsuario2);   


//consultar al usuario nombre, edad, estatura y peso
// calcular el IMC (Indice de Masa Corporal) y mostrar un mensaje segun el resultado
// IMC = peso / (estatura * estatura)


//solicitar nombre y cantidad de pesos, Conversion de pesos a otras monedas
//calcular y mostrar el equivalete de esa cantidad de pesos en dolares, euros y libras esterlinas
//mostrar el resultado con formato de moneda 

//en ambos ejercicios hacer comentarios describiendo las funcionalidades 

// Solicitar la edad al usuario y mostrarla
// Console.WriteLine("Ingresa tu edad:");
// int edadejer = int.Parse(Console.ReadLine());
// Console.WriteLine("Tu edad es: " + edadejer);

// Solicitar la estatura al usuario en centímetros y mostrarla
// Console.WriteLine("Ingresa tu estatura en cm:");
// int estatura = int.Parse(Console.ReadLine());
// Console.WriteLine("Tu estatura es: " + estatura + " cm");

// Solicitar el peso al usuario en kilogramos y mostrarlo
// Console.WriteLine("Ingresa tu peso en kg:");
// int peso = int.Parse(Console.ReadLine());
// Console.WriteLine("Tu peso es: " + peso + " kg");

// // Calcular el IMC (Índice de Masa Corporal)
// // La estatura debe estar en metros para el cálculo
// double estaturaMetros = estatura / 100.0; // Convertir cm a metros
// double imc = peso / (estaturaMetros * estaturaMetros);
// Console.WriteLine("Tu IMC es: " + imc.ToString("F2")); // Mostrar el IMC con dos decimales

// // Mostrar mensaje según el resultado del IMC
// if (imc < 18.5)
// {
//     // Bajo peso
//     Console.WriteLine(nombreUsuario + " tienes bajo peso");
// }
// else if (imc >= 18.5 && imc < 25)
// {
//     // Peso normal
//     Console.WriteLine(nombreUsuario + " tu peso es normal");
// }
// else if (imc >= 25 && imc < 30)
// {
//     // Sobrepeso
//     Console.WriteLine(nombreUsuario + " tienes sobrepeso");
// }
// else
// {
//     // Obesidad
//     Console.WriteLine(nombreUsuario + " tienes obesidad");
// }
// // Solicitar nombre y cantidad de pesos, conversión de pesos a otras monedas
// // Calcular y mostrar el equivalente en dólares, euros y libras esterlinas
// // Mostrar el resultado con formato de moneda y validar entradas

// double cantidadPesosColombianos = 0;
// bool entradaValida = false;

// while (!entradaValida)
// {
//     Console.WriteLine("Ingrese la cantidad de pesos colombianos:");
//     string entrada = Console.ReadLine();
//     if (double.TryParse(entrada, out cantidadPesosColombianos) && cantidadPesosColombianos >= 0)
//     {
//         entradaValida = true;
//     }
//     else
//     {
//         Console.WriteLine("Por favor, ingrese un número válido y positivo.");
//     }
// }

// // Tasas de cambio (ejemplo, pueden variar)
// double tasaPesoMexicano = 0.0043; // 1 COP = 0.0043 MXN (ejemplo)
// double tasaDolar = 0.00025;       // 1 COP = 0.00025 USD (ejemplo)
// double tasaEuro = 0.00023;        // 1 COP = 0.00023 EUR (ejemplo)

// double pesosMexicanos = cantidadPesosColombianos * tasaPesoMexicano;
// double dolares = cantidadPesosColombianos * tasaDolar;
// double euros = cantidadPesosColombianos * tasaEuro;

// Console.WriteLine("Equivalente en pesos mexicanos: " + pesosMexicanos.ToString("C2"));
// Console.WriteLine("Equivalente en dólares: " + dolares.ToString("C2"));
// Console.WriteLine("Equivalente en euros: " + euros.ToString("C2"));


// variables en c#
// int edadtipo = 30;
// float pi = 3.14f;
// char letra = 'B';
// string nombre = "Ana";
// bool esMayor = true;


// Console.WriteLine("ingrese su edad");
// sbyte edadusuario = sbyte.Parse(Console.ReadLine());
// sbyte parametroedad1 = 18;


// mayor o igual 
// if (edadusuario >= parametroedad1)
// {
//     Console.WriteLine("usted es mayor de edad");
// }
// else
// {
//     Console.WriteLine("usted es menor de edad");
// }

// menor o igual

// Console.WriteLine("ingrese su sueldo");
// decimal sueldousuario = convert.ToDecimal(Console.ReadLine());
// decimal parametrodesueldo = 3000m;


// if anidado

// cualidades persona:
// edad 
// Console.WriteLine("ingrese su edad: ");
// sbyte edadpersona = sbyte.Parse(Console.ReadLine());


// // estado civil persona:
// Console.WriteLine("estado civil: ");
// string estadocivilpersona = Console.ReadLine();

// // responsabilidad
// Console.WriteLine("eres responsable: ");
// bool responsable = bool.Parse(Console.ReadLine());


// // hijos
// Console.WriteLine("hijos (responde: sin hijos, con hijos): ");
// string hijosestado = Console.ReadLine();



// // parametros 
// sbyte parametroedadpersona = 18;
// string parametroestadocivil = "soltero";
// bool parametroresponsable = true;
// string parametrohijos = "sin hijos";

// if (edadpersona >= parametroedadpersona) {
//     Console.WriteLine("usted es mayor de edad");

//     // segundo if 
//     if (estadocivilpersona == parametroestadocivil)
//     {
//         Console.WriteLine("usted es soltero, lo cual es ideal para el puesto");
//         // tercer if
//         if (responsable == parametroresponsable)
//         {

//             Console.WriteLine("usted es mayor de edad, soltero y responsable");
//             // cuarto if 
//             if (hijosestado != parametrohijos)
//             {
//                 Console.WriteLine("usted es el candidato ideal para el puesto");
//             }
//             else
//             {
//                 Console.WriteLine("usted tiene hijos, lo cual no es ideal");
//             }
//         }
//         else
//         {
//             Console.WriteLine("usted es no es responsable, lo cual no es ideal para el puesto   ");
//         }


//     }
//     else
//     {
//         Console.WriteLine("usted no es soltero, lo cual no es ideal para el puesto");
//     }

// } else {
//     Console.WriteLine("usted es menor de edad, lo cual no es ideal para el puesto");
// }



// uso de operadors logicos con if compuesto 


// if (edadpersona >= parametroedadpersona && estadocivilpersona == parametroestadocivil && responsable == parametroresponsable && hijosestado != parametrohijos)
// {
//     Console.Writeline("usted es el candidato ideal para el puesto");

// }
// else
// {
//     Console.WriteLine("usted no es ideal para el puesto");
// }

// operador logigo OR (||), si al menos una condicion es verdadera, se cumple la condicion del if
// if (edadpersona >= parametroedadpersona || estadocivilpersona == parametroestadocivil || responsable == parametroresponsable || hijosestado != parametrohijos)
// {
//     Console.Writeline("usted es el candidato ideal para el puesto");

// }
// else
// {
//     Console.WriteLine("usted no es ideal para el puesto");
// }


//  ---- EJMPLO ---- tipos de producto: tv, cel, tablet

// Console.WriteLine("ingrese el tipo de producto");
// string tipoproducto = Console.ReadLine();
// // parametros
// string parametrotv = "tv";
// string parametrotablet = "tablet";
// string parametrocel = "cel";

// // Variable de precio
// int precioproducto = 0;

// if (tipoproducto == parametrotv)
// {
//     precioproducto = 5000;
//     Console.WriteLine("el precio del producto es: " + precioproducto);
// }
// else
// {
//     if (tipoproducto == parametrotablet)
//     {
//         precioproducto = 2000000;
//         Console.WriteLine("el precio del producto es: " + precioproducto);
//     }
//     else
//     {
//         if (tipoproducto == parametrocel)
//         {
//             precioproducto = 600000;
//             Console.WriteLine("el precio del producto es: " + precioproducto);
//         }
//         else
//         {
//             Console.WriteLine("el producto no existe");
//         }
//     }
// }

// // con ||

// if (tipoproducto >= parametrotv || tipoproducto == parametrotablet || tipoproducto == parametrocel )
// {
//     precioproducto = 5000;
//     Console.Writeline("el precio del producto es: " + precioproducto);

// }
// else
// {
//     Console.WriteLine("usted no es ideal para el puesto");
// }

// switch (tipoproducto)
// {
//     case "tv":
//         precioproducto = 5000;
//         Console.WriteLine("el precio del producto es: " + precioproducto);
//         break;
//     case "tablet":
//         precioproducto = 2000000;
//         Console.WriteLine("el precio del producto es: " + precioproducto);
//         break;
//     case "cel":
//         precioproducto = 600000;
//         Console.WriteLine("el precio del producto es: " + precioproducto);
//         break;
//     default:
//         Console.WriteLine("el producto no existe");
//         break;
// }

//

// Console.WriteLine("seleccione una opcion: ");
// Console.WriteLine("1. Mostrar fecha actual");
// Console.WriteLine("2. mostra nombre del creador");
// Console.WriteLine("3. mostrar mensaje motivador ");
// Console.WriteLine("4. salir del programa");
// string opcion = Console.ReadLine();

// switch (opcion)
// {
//     case "1":
//     Console.WriteLine("Fecha actual: " + DateTime.Now.ToString("dd/MM/yyyy"));
//         break;
//         case "2":
//     Console.WriteLine("by Sebastian Wilson");
//         break;
//         case "3":
//     Console.WriteLine("Eres maravilloso y capaz de lograr todo lo que te propongas");
//         break;
//         case "4":
//     Console.WriteLine("saliendo del programa...");
//         break;
//     default:
//     Console.WriteLine("la opcion no es valida"); 
//         break;  
// }


// aplicacion tipo consola que determine los niveles de valgo, 
// que tenga rangos, 5- 10 nivel a 11- 15 nivel b (masomenos 4 rangos )

// Console.WriteLine("ingrese su nombre ");
// string nombrepaciente = Console.ReadLine();

// Console.WriteLine("ingrese su edad ");
// int edadpaciente = int.Parse(Console.ReadLine());

//  Console.WriteLine("ingrese su nivel de valgo (1-20) ");
//     int valgo = int.Parse(Console.ReadLine());


// if (edadpaciente <= 10 )
// {
//     if (valgo <= 13)
//     {
//         Console.WriteLine($"hola {nombrepaciente} tienes un nivel de valgo normal que se restaurar con el tiempo al estandar normal");
//     }
//     else
//     {
//         Console.WriteLine("si su valgo es mayor a 13 considere consultar un medico para que se puedan aplicar medidas de correción ");
//     }


// }
// else if (edadpaciente >= 11 && edadpaciente <= 120)
// {
//     if (valgo <= 8)
//     {
//         Console.WriteLine($"hola {nombrepaciente} tienes un nivel de valgo normal y no hay de que preocuparse");
//     }
//     else
//     {
//         Console.WriteLine($"hola {nombrepaciente} tienes un nivel de valgo anormal superior a 7, considere consultar un medico para que se puedan aplicar medidas de correción ");
//     }
// }

// cajero automatico, que permita retirar dinero, consultar saldo, ingresar dinero y salir del programa
// Console.WriteLine("Bienvenido al cajero automático");
// Console.Write("ingrese su nombre: ");
// string usuario = Console.ReadLine();



// bool continuar = true;

// while (continuar)
// {
//     Console.WriteLine($"Hola {usuario}, seleccione una de las siguientes opciones:");
//     Console.WriteLine("1. retirar dinero");
//     Console.WriteLine("2. consultar saldo ");
//     Console.WriteLine("3. Ingresar dinero");
//     Console.WriteLine("4. Salir");
//     Console.Write("Ingrese el número de la opción elegida: ");
//     string opcion = Console.ReadLine();
//     decimal saldo;
//     decimal nuevosaldo;

//     // ---
//     switch (opcion)
//     {
//         case "1":
//             saldo = 500000; // saldo inicial
//             Console.WriteLine("Ingrese la cantidad a retirar: ");
//             int saldoRetiro = int.Parse(Console.ReadLine());
//             if (saldo <= saldoRetiro)
//             {
//                 Console.WriteLine("Saldo insuficiente para realizar el retiro.");
//             }
//             else
//             {
//                 nuevosaldo = saldo - saldoRetiro;
//                 Console.WriteLine($"Retiro exitoso. Su nuevo saldo es: {nuevosaldo}");
//             }
//             break;
//         case "2":
//             saldo = 500000; // saldo inicial
//             Console.WriteLine($"Su saldo actual es: {saldo}");
//             break;
//         case "3":
//             saldo = 500000; // saldo inicial
//             Console.WriteLine("Ingrese la cantidad a ingresar: ");
//             decimal cantidadIngreso = decimal.Parse(Console.ReadLine());
//             nuevosaldo = saldo + cantidadIngreso;
//             Console.WriteLine($"Ingreso exitoso. Su nuevo saldo es: {nuevosaldo}");
//             break;

//         case "4":
//             Console.WriteLine("Gracias por usar el cajero automático. ¡Hasta luego!");
//             continuar = false; // salir del bucle
//             break; 

//         default:
//             Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
//             break;
//     }
    
// }


//? ciclos 

// casi siempre va a comparar un dato con otro.
// entre parentesis solo van los parametros y estos parametros en los ciclos especifican desde donde empieza un ciclo y donde termina 

// i+= 4 : de cuanto en tanto el codigo va a realizar la operacion (cada 4 conteos)
// i++ : de uno en uno 


//! ciclo for

// for (int i = 1; i == 10; i++){
//     Console.WriteLine("Edad: ");
//     int edad = int.Parse(Console.ReadLine());
//     Console.WriteLine("Edad es "+ edad);
// }



//! ciclo while 
// cuando no se una cantidad fija de veces que se debe repetir un ciclo utilizamos el while 

// Console.WriteLine("Edad: ");
// int edad = int.Parse(Console.ReadLine());
// int edadparametro = 90;
// while (edad != edadparametro){
//     Console.WriteLine("Puede Igresar");

//     Console.WriteLine("Edad: ");
//     edad = int.Parse(Console.ReadLine());
// }




//! ciclo do while
// en el while verifica que se ingrese el dato para que el ciclo si se puede ejecutar 
// el ciclo do while por lo menos se ejecuta una vez y ya estando dentro del ciclo valida 

// sbyte edadusuario = 0;
// sbyte parametrocentinela = 99; 

// do{
//     Console.WriteLine("edad: "); 
//     edad = sbyte.Parse(Console.ReadLine());
// }while(edad != parametrocentinela);


// - imc
// - conversion de pesos 
// - sistema adminitrativo  
// - contador de agua 


//? ARRAYS: almacenar mas de un dato en una variable

// ejemplo: 
// --string[] nombres = new string[5]; // 5 es la cantidad de datos que se pueden almacenar en el array
// para agregar a ese array utilizamos extension .Add 


// --string[] nombres2 = new string[] {"Juan", "Pedro", "Maria", "Jose", "Ana"}; // se pueden inicializar los datos al momento de crear el array



// foreach (var item in collection){

// }

// foreach (var nombre in nombres2){
// Console.WriteLine(nombre); 
// }


// LISTAS 

// List<string> nombres = new List<string>();
// nombres.Add("Juan");
// nombres.Add("Pedro");
// nombres.Add("Maria");

// Console.WriteLine(nombres);


// List<string> anios = new List<string>();
// anios.Add(2092);
// anios.Add(1987);
// anios.Add(2009);

// Console.WriteLine(anios);


//? DICCIONARIO : tiene dos elementos clave, 1. la clave, 2. el valor. en donde se tiene que especificar el tipo de cada uno (que la clave sea tipo entero y los valores string)

// Dictionary<int, string> lista_productos = new Dictionary<int, string>(){
// {1, "Arroz"},
// {2, "Frijol"},
// {3, "Aceite"},
// {4, "Sal"},
// {5, "Azucar"}
// };

// foreach (var producto in lista_productos){
//     Console.WriteLine("Clave: " + producto.Key + " Valor: " + producto.Value);
// }


// inventario con control de stock 

// inicio de sesión 

// mensaje de bienvenida 
// Console.WriteLine("Bienvenido al sistema de stock administrador, inicie sesión para continuar");
// string nombreadmin = "admin";
// string contraseña = "12345";

// Console.WriteLine("USUARIO: "); 
// string usuarioingresado = Console.ReadLine(); 
// Console.WriteLine("CONTRASEÑA: "); 
// string contraseñaingresada = Console.ReadLine();

// if (nombreadmin == usuarioingresado && contraseña == contraseñaingresada) {
//     Console.WriteLine("CAMPOS CORRECTAMENTE INGRESADOS");

//     Console.WriteLine("Bienvenido al sistema de stock " + usuarioingresado);
//     Console.WriteLine("Seleccione una de las siguientes acciones para llevar a cabo");

//     // diccionario para almacenar los productos
//     Dictionary<int, string> lista_productos = new Dictionary<int, string>();
//     bool continuar = true;

//     while (continuar)
//     {

//         // Menú 
//         Console.WriteLine("1. Agregar producto");
//         Console.WriteLine("2. Eliminar producto");
//         Console.WriteLine("3. buscar producto");
//         Console.WriteLine("4. mostrar todos los productos");
//         Console.WriteLine("5. salir del sistema");
//         string opcion = Console.ReadLine();


//         switch (opcion)
//         {
//             case "1":
//                 Console.WriteLine("Ingrese el nombre del nuevo producto");
//                 string nombrenuevoproducto = Console.ReadLine();
//                 Console.WriteLine("Ingrese la llave del nuevo producto");
//                 int llavenuevoproducto;

//                 if (int.TryParse(Console.ReadLine(), out llavenuevoproducto))
//                 {
//                     if (!lista_productos.ContainsKey(llavenuevoproducto))
//                     {
//                         lista_productos.Add(llavenuevoproducto, nombrenuevoproducto);
//                         Console.WriteLine("Producto agregado con exito");
//                     }
//                     else
//                     {
//                         Console.WriteLine("Ya existe un producto con esa llave");
//                     }
//                 }
//                 else
//                 {
//                     Console.WriteLine("La llave debe ser un número entero. Intente de nuevo.");
//                     continue; // Vuelve al inicio del ciclo para pedir la opción nuevamente
//                 }
//                 break;


//             case "2":
//                 Console.WriteLine("Ingrese la llave del producto a eliminar");
//                 int llaveproductoeliminar;
//                 if (int.TryParse(Console.ReadLine(), out llaveproductoeliminar)) {
//                     if (lista_productos.Remove(llaveproductoeliminar))
//                     {
//                         Console.WriteLine("Producto elimnado con exito");
//                     }
//                     else
//                     {
//                         Console.WriteLine("Producto no encontrado");
//                     }
//                 } else {
//                     Console.WriteLine("la llave debe ser un número");
//                 }
//                 break;
//              case "3": //buscar un producto 
//                 Console.WriteLine("Ingrese la llave del producto a buscar");
//                 int IDproductoBuscar;
//                 if (int.TryParse(Console.ReadLine(), out IDproductoBuscar))
//                 {
//                     if (lista_productos.TryGetValue(IDproductoBuscar, out string nombredelproducto))
//                     {
//                         Console.WriteLine($"Producto encontrado: {nombredelproducto}");
//                     }
//                     else
//                     {
//                         Console.WriteLine($"no se encontro el producto {IDproductoBuscar}");
//                     }
//                 }
//                 else
//                 {
//                     Console.WriteLine("La llave debe ser un número. ");
//                 }
//                 break;

//             case "4": //mostrar todos los productos
//                 if (lista_productos.Count > 0) {
//                     foreach (var producto in lista_productos) {
//                         Console.WriteLine($"llave: {producto.Key} producto: {producto.Value}");
//                     }
//                 } else {
//                     Console.WriteLine("No hay productos en el inventario");
//                 }
//                 break;

//             case "5":
//                 Console.WriteLine("te gustaria realizar una encuesta de sactisfacción(si/no)");
//                 string respuesta = Console.ReadLine();
//                 if (respuesta == "no")
//                 {
//                     Console.WriteLine("saliendo del sistema... Vuelva pronto");
//                     continuar = false;
//                 }
//                 else
//                 {
//                     Console.WriteLine("BIENVENIDO A LA ENCUESTA DE SACTISFACCIÓN DEL SISTEMA ADMINISTRATIVO, A CONTINUACIÓN PUNTUE DEL 1 AL 5 CADA UNO DE LOS CAMPOS CORRESPONDIENTES Y AL FINAL SE LE DIRA QUE TAN SACTISFECHO ESTA");

//                     Console.WriteLine("Que le parecio la captura de errores en el sistema");
//                     int preguntauno = int.Parse(Console.ReadLine());

//                     Console.WriteLine("Que le parecieron las opciones del sistema");
//                     int preguntados = int.Parse(Console.ReadLine());

//                     Console.WriteLine("Que tan facil le parecio aprender a usar el sistema");
//                     int preguntatres = int.Parse(Console.ReadLine());

//                     Console.WriteLine("que tan sactisfecho esta con el sistema de inventario en general");
//                     int preguntacuatro = int.Parse(Console.ReadLine());

//                     Console.WriteLine("La navegación entre menús y opciones es sencilla");
//                     int preguntacinco = int.Parse(Console.ReadLine());


//                     int sumadeencuesta = preguntauno + preguntados + preguntatres + preguntacuatro + preguntacinco;

//                     if (sumadeencuesta <= 5)
//                     {
//                         Console.WriteLine("Muy insatisfecho");
//                     }
//                     else if (sumadeencuesta <= 10 && sumadeencuesta >= 6)
//                     {
//                         Console.WriteLine("Insatisfecho");
//                     }
//                     else if (sumadeencuesta >= 11 && sumadeencuesta <= 15)
//                     {
//                         Console.WriteLine("Neutral");
//                     }
//                     else if (sumadeencuesta >= 16 && sumadeencuesta <= 20)
//                     {
//                         Console.WriteLine("sactisfecho");
//                     }
//                     else if (sumadeencuesta >= 21 && sumadeencuesta <= 25)
//                     {
//                         Console.WriteLine("Muy sactisfecho");
//                     }
//                     else
//                     {
//                         Console.WriteLine("Datos incorrectos, vuelva a intentar");

//                     }
//                     Console.WriteLine("Gracias por completar la encuesta, saliendo del sistema... Vuelva pronto");
//                     continuar = false; 
//                 }
                
//                 break;

//             default:
//                 Console.WriteLine("Opción No Valida");
//                 break;
//         }
//     }





// }else{
//      Console.WriteLine("DATOS INCORRECTOS, VUELVA A INTENTAR");
// }
// 
// Caso de Uso 1: Administrar inventario
// Nombre: Administrar inventario
// ID: CU-001
// Actor principal: Administrador del sistema
// Descripción: Permite agregar, eliminar, buscar y mostrar productos dentro del inventario.
// Precondiciones:

// El usuario debe iniciar sesión correctamente con credenciales válidas.

// Flujo principal:

// El administrador inicia sesión.

// El sistema muestra un menú con las opciones disponibles:

// Agregar producto

// Eliminar producto

// Buscar producto

// Mostrar todos los productos

// Salir

// El administrador selecciona una opción y sigue las instrucciones en pantalla.

// El sistema valida la información ingresada (por ejemplo, que la llave sea un número y que no se repita).

// El sistema actualiza la lista de productos y muestra mensajes de confirmación o error.

// Flujos alternativos:

// A1: Si el producto ya existe con la misma llave, el sistema muestra un mensaje de error.

// A2: Si se intenta eliminar o buscar un producto que no existe, el sistema muestra un mensaje de advertencia.

// A3: Si el usuario selecciona "Salir", se le ofrece realizar la encuesta de satisfacción antes de cerrar.

// Postcondiciones:

// El inventario queda actualizado con los cambios realizados.

// Requisitos especiales:

// Uso exclusivo para usuarios con credenciales válidas.

// Prioridad: Alta

// Caso de Uso 2: Realizar encuesta de satisfacción
// Nombre: Realizar encuesta de satisfacción del sistema
// ID: CU-002
// Actor principal: Administrador (usuario que cierra sesión)
// Descripción: Permite que el usuario evalúe la experiencia de uso del sistema mediante una serie de preguntas puntuadas del 1 al 5.
// Precondiciones:

// El usuario debe haber usado el sistema de inventario y seleccionar "sí" cuando se le pregunte si desea realizar la encuesta.

// Flujo principal:

// El sistema pregunta si el usuario desea realizar la encuesta de satisfacción.

// El usuario responde "sí".

// El sistema presenta 5 preguntas relacionadas con la experiencia de uso del sistema.

// El usuario responde cada pregunta con un valor del 1 al 5.

// El sistema suma las puntuaciones y clasifica el nivel de satisfacción:

// Muy insatisfecho

// Insatisfecho

// Neutral

// Satisfecho

// Muy satisfecho

// El sistema muestra el resultado y agradece al usuario.

// Flujos alternativos:

// A1: Si el usuario responde "no" a la encuesta, el sistema finaliza la ejecución directamente.

// A2: Si las respuestas no están en el rango 1-5, el sistema muestra un mensaje de datos incorrectos.

// Postcondiciones:

// El sistema registra (o en este caso, muestra) el nivel de satisfacción final del usuario.

// Requisitos especiales:

// Todas las respuestas deben estar en el rango de 1 a 5.

// Prioridad: Media
