using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Deneme2
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Lütfen şifreyi giriniz:");
            string sifre = Console.ReadLine();

            if (sifre == "1234")
            {
                Console.WriteLine("Giriş Başarılı!");
            }
            else
            {
                Console.WriteLine("Hatalı Şifre!");
            }
        }
    }
}
