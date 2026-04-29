//UN PROGRAMA QUE PIDA AL USUARIO 2 NUMEROS ENTRE EL 1 Y EL 10, Y SI EL SEGUNDO NÚMERO ES MAYOR AL PRIMERO
//IMPRIMA LOS NÚMEROS ENTRE ELLOS, DE LO CONTRARIO IMPRIMA UN MENSAJE DE ERROR
//SI LOS NÚMEROS NO SON ENTRE 1 Y 10, IMPRIMA UN MENSAJE DE ERROR

//1. Inicio
//2. Pedir al usuario el primer número y guardar en num1
Console.Write("Ingrese el primer número (entre 1 y 20)> ");
int num1 = int.Parse(Console.ReadLine());

//3. Pedir al usuario el segundo número y guardar en num2
Console.Write("Ingrese el segundo número (entre 1 y 20)> ");
int num2 = int.Parse(Console.ReadLine());

//4. Crear una condición que evalúe si los números estánd entro del 1 y el 20, de los contrario imprimir error
if (num1 > 0 && num2 < 21 && num1 < num2)
{
    string[] numle = {"Uno", "Dos", "Tres", "Cuatro", "Cinco", "Seis","Siete","Ocho","Nueve","Diez","Once","Doce","Trece","Catorce","Quince","Dieciséis","Diecisiete","Dieciocho","Diecinueve","Veinte" };
   for (int i = num1; i < num2; i++)
    {
        Console.WriteLine(numle[i]);
    }

}
else
{
    Console.WriteLine("Error, los números deben ser entre el 1 y el 10");
}
//5. Fin