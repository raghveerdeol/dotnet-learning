const string input = "<div><h2>Widgets &trade;</h2><span>5000</span></div>";

string quantity = "";
string output = "";

// Your work here
string openSpan = "<span>";
string closeSpan = "</span>";

int openSpanIndex = input.IndexOf(openSpan);
openSpanIndex += openSpan.Length;

int closeSpanIndex = input.IndexOf(closeSpan);
int quantityLength = closeSpanIndex - openSpanIndex;
quantity = $"Quantity: {input.Substring(openSpanIndex, quantityLength)}";

string openDiv = "<div>";
string closeDiv = "</div>";

int openDivIndex = input.IndexOf(openDiv);
output = $"Output: {input.Remove(openDivIndex, openDiv.Length)}";

int closeDivIndex = output.IndexOf(closeDiv);
output = output.Remove(closeDivIndex, closeDiv.Length);
output = output.Replace("trade", "reg");
Console.WriteLine(quantity);
Console.WriteLine(output);