// string first = "Hello";
// string second = "world";
// string result = string.Format("{0} {1}!", first, second);
// Console.WriteLine(result);

// decimal price = 123.45m;
// int discount = 50;
// Console.WriteLine($"Price: {price:C} (Save {discount:C})");

// decimal measurement = 123456.78912m;
// Console.WriteLine($"Measurement: {measurement:N5} units");

// decimal tax = .36785m;
// Console.WriteLine($"Tax rate: {tax:P2}");

// int invoiceNumber = 1201;
// decimal productShares = 25.4568m;
// decimal subtotal = 2750.00m;
// decimal taxPercentage = .15825m;
// decimal total = 3185.19m;

// Console.WriteLine($"Invoice Number: {invoiceNumber}");
// Console.WriteLine($"Share: {productShares:N3} Prodcut");
// Console.WriteLine($"Sub Total: {subtotal:C}");
// Console.WriteLine($"Tax: {taxPercentage:P2}");
// Console.WriteLine($"Total: {total:C}");

// string input = "Pad this";
// Console.WriteLine(input.PadLeft(12, '-'));

// string paymentId = "769C";
// string payeeName = "Mr. Stephen Ortega";
// string paymentAmount = "$5,000.00";

// var formattedLine = paymentId.PadRight(6);
// formattedLine += payeeName.PadRight(24);
// formattedLine += paymentAmount.PadLeft(10);

// Console.WriteLine(formattedLine);

string customerName = "Ms. Barros";

string currentProduct = "Magic Yield";
int currentShares = 2975000;
decimal currentReturn = 0.1275m;
decimal currentProfit = 55000000.0m;

string newProduct = "Glorious Future";
decimal newReturn = 0.13125m;
decimal newProfit = 63000000.0m;

// Your logic here

Console.WriteLine($"Dear {customerName},");
Console.WriteLine($"As a customer of our {currentProduct} offering we are excited to tell you about a new financial product that would dramatically increase your return.\n");
Console.WriteLine($"Currently, you own {currentShares:N2} shares at a return of {currentReturn:P2}.\n");
Console.WriteLine($"Our new product, Glorious Future offers a return of {newReturn:P2}. Given your current volume, your potential profit would be {newProfit:C2}.\n");
Console.WriteLine("Here's a quick comparison:\n");

string comparisonMessage = "";
// Your logic here
comparisonMessage = $"{currentProduct.PadRight(20)} {String.Format("{0:P}", currentReturn).PadRight(10)} {currentProfit:C2} \n";
comparisonMessage += $"{newProduct.PadRight(20)} {String.Format("{0:P}", newReturn).PadRight(10)} {newProfit:C2}";


Console.WriteLine(comparisonMessage);
