// ------------------------------
// Uebung_4_3
// ------------------------------

namespace Uebung_4_3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(umkehren("hallo"));
    }
    tatic string Umkehren(string text)
    {
        string ret = "";
        foreach (char c in text)
        {
            ret = c + ret;
        }
        return ret;
    }
}
