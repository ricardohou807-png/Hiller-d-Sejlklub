public class Forening
{
    // Properties
    public string Foreningsnavn { get; set; }
    public string Adr { get; set; }
    public string Mail { get; set; }
    public string Web { get; set; }

    // Konstruktør
    public Forening(string foreningsnavn, string adr,
                    string mail, string web)
    {
        Foreningsnavn = foreningsnavn;
        Adr = adr;
        Mail = mail;
        Web = web;
    }
}