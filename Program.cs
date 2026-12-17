using System;
using System.Text;

namespace ZenehallgatasNT21;

class Program
{
    static void Main(string[] args)
    {
        ReadOnlySpan<char> bemenetElso = Console.ReadLine().AsSpan().Trim();
        int whitespace = bemenetElso.IndexOf(' ');

        int dalokSzama = int.Parse(bemenetElso.Slice(0, whitespace));
        int hanyDb = int.Parse(bemenetElso.Slice(whitespace+1).TrimStart());
        
        int[] szamokMp = new int[dalokSzama];
        int[] prefix = new int[dalokSzama+1];
        ReadOnlySpan<char> bemenetKetto = Console.ReadLine().AsSpan().Trim();

        for (int i = 0; i < dalokSzama; i++)
        {
            int whitespaceKetto = bemenetKetto.IndexOf(' ');
            
            if (whitespaceKetto == -1)
            {
                szamokMp[i] = int.Parse(bemenetKetto); 
            }
            else
            {
                szamokMp[i] = int.Parse(bemenetKetto.Slice(0, whitespaceKetto));
                bemenetKetto = bemenetKetto.Slice(whitespaceKetto + 1).TrimStart();
            }
            
            prefix[i+1] = prefix[i]+szamokMp[i];
        }
        
        int[] szamokMikor = new int[hanyDb];
        ReadOnlySpan<char> bemenetHarom = Console.ReadLine().AsSpan().Trim();
        

        for (int i = 0; i < hanyDb; i++)
        {
            
            int whitespaceHarom = bemenetHarom.IndexOf(' ');
            if (whitespaceHarom == -1)
            {
                szamokMikor[i] = int.Parse(bemenetHarom); 
            }
            else
            {
                szamokMikor[i] = int.Parse(bemenetHarom.Slice(0, whitespaceHarom));
                bemenetHarom = bemenetHarom.Slice(whitespaceHarom + 1).TrimStart();
            }
        }

        StringBuilder kiiras = new StringBuilder();

        for (int i = 0; i < hanyDb; i++)
        {
            int maradek = szamokMikor[i] % prefix[dalokSzama];
            
            int binary = Array.BinarySearch(prefix, maradek);

            if (binary < 0)
            {
                binary = ~binary;
            }

            if (i > 0) kiiras.Append(' ');
            kiiras.Append(binary);
        }
        
        Console.WriteLine(kiiras);
    }
}