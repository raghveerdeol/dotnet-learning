//non si puo convertire string in int in modo implicito
// int first = 2;
// string second = "4";
// int result = first + second;
// Console.WriteLine(result);


//non perde dati
// int myInt = 3;
// Console.WriteLine($"int: {myInt}");

// decimal myDecimal = myInt;
// Console.WriteLine($"decimal: {myDecimal}");


//perde dati
// decimal myDecimal = 3.14m;
// Console.WriteLine($"decimal: {myDecimal}");
//conversione esplicita attraevrso il cast (int)
// int myInt = (int)myDecimal;
// Console.WriteLine($"int: {myInt}");

// decimal myDecimal = 1.23456789m;
// float myFloat = (float)myDecimal;
// Console.WriteLine($"Decimnal : {myDecimal}");
// Console.WriteLine($"Float : {myFloat}");

string[] values = {"12,3", "45", "ABC", "11", "DEF"};
double total = 0.0;
string message = "";
foreach(string value in values)
{
    double result;
    if (Double.TryParse(value, out result))
    {
    // Regola 2: se il valore è numerico, aggiungerlo al totale.
        total += result;
    }
    else
    {
    // Regola 1: se il valore è alfabetico, concatenarlo per formare un messaggio.
        message += value;
    }
}
Console.WriteLine($"Message: {message}");
Console.WriteLine($"Total: {total}");