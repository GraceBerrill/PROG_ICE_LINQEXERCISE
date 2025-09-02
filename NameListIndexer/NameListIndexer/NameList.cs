using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Threading.Tasks;

namespace NameListIndexer
{
    internal class NameList
    {
        //Private list to hold names
        private List<string> namelist = new List<string>();
        public int Count => namelist.Count;

        //Indexer to get or set a name
        public string this[int index]
        {

            get
            {
                if (index >= 0 && index < namelist.Count)
                {
                    return namelist[index];
                }
                else
                {
                    throw new IndexOutOfRangeException("Index is out of range.");
                }
            }

            set
            {
                if (index >= 0 && index < namelist.Count)
                {
                    namelist[index] = value;
                }
                else if (index == namelist.Count)
                {
                    namelist.Add(value);
                }
                else
                {
                    throw new IndexOutOfRangeException("Index is out of range.");
                }
            }
        }
    }

}
