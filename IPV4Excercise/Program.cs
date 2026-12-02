
// A valid IPv4 address consists of four numbers separated by dots

// 1.1.1.1 and 255.255.255.255 are examples of valid IP addresses.

string IPv4 = "";
string? userInput;

GetIPv4();
ValidateIPv4();

void GetIPv4()
{
    do
    {
        Console.WriteLine("Enter an IPv4 address");
        userInput = Console.ReadLine();
        if (userInput != null && userInput.Trim() != "")
        {
            IPv4 = userInput;
        }
    } while (IPv4 == "");
}

void ValidateIPv4()
{
    // The IPv4 address is provided as a string. You can assume that it only consists of digits and dots
    string[] IPv4Parts = IPv4.Split(".");
    bool isValid = IPv4Parts.Length == 4 ? true : false;

    if (isValid == true)
    {
        foreach (string part in IPv4Parts)
        {
            if (part.Trim() == "")
            {
                isValid = false;
                break;
            }
            if(LeadingZero(part))
            {
                isValid = false;
                break;
            }
            if(!IsBetween1And255(part))
            {
                isValid = false;
                break;
            }
            
        }
    }
    if (isValid)
    {
        Console.WriteLine("IPv4 is valid!");
    } 
    else
    {
        Console.WriteLine("IPv4 is not valid!");
    }
}

// Each number must not contain leading zeroes
bool LeadingZero(string part)
{
    if (part.StartsWith("0"))
    {
        return true;
    }
    return false;
}
// Each number must range from 0 to 255
bool IsBetween1And255(string part)
{
    int number;
    if(int.TryParse(part, out number))
    {
        if (number >= 0 && number <= 255)
        {
            return true;
        }
    }
    return false;
}