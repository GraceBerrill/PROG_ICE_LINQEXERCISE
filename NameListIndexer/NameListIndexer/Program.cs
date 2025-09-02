using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NameListIndexer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Store names in a list using an indexer
            NameList names = new NameList();
            names[0] = "Mathew";
            names[1] = "Jane";
            names[2] = "Pete";
            names[3] = "Regan";

            //Print names
            for(int i = 0; i < names.Count; i++)
            {
                Console.WriteLine($"Index {i}: {names[i]}");
            }
        }
    }
}
