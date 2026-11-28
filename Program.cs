Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("|----------------------|");
Console.WriteLine("+--- Entrada Válida ---+");
Console.WriteLine("|----------------------|");
Console.ResetColor();

int nrdigitado = -1;

while ( nrdigitado < 0 || nrdigitado > 9)
{
    Console.Write("|Digite um número de 1 e 9 (pressione 0 para cancelar)..: ");

    nrdigitado = Convert.ToInt32(Console.ReadLine());
}

if (nrdigitado == 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Operação cancelada.");
    Console.ResetColor();
}
else
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"Número selecionado = {nrdigitado} ");
    Console.ResetColor();

}