string[,] corporate = 
{
    {"Robert", "Bavin"}, {"Simon", "Bright"},
    {"Kim", "Sinclair"}, {"Aashrita", "Kamath"},
    {"Sarah", "Delucchi"}, {"Sinan", "Ali"}
};

string[,] external = 
{
    {"Vinnie", "Ashton"}, {"Cody", "Dysart"},
    {"Shay", "Lawrence"}, {"Daren", "Valdes"}
};

string externalDomain = "hayworth.com";

for (int i = 0; i < corporate.GetLength(0); i++) 
{
    CreateEmail(corporate[i, 0], corporate[i,1], "contoso.com");
}

for (int i = 0; i < external.GetLength(0); i++) 
{
    CreateEmail(external[i, 0], external[i,1], externalDomain);
}

void CreateEmail(string name, string lastName, string domain)
{
    string first2NameChar = name.Substring(0, 2);
    string email = $"{first2NameChar.Trim().ToLower()}{lastName.Trim().ToLower()}@{domain.Trim().ToLower()}";
    Console.WriteLine(email);
}