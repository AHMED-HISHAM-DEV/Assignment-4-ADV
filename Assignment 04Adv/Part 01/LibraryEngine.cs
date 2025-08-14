using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Assignment_04Adv.Part_01
{
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> blist, Func<Book, string> FEMD)
        {
            foreach (Book B in blist)
            {
                Console.WriteLine(FEMD(B));
            }
        }
    }
}
