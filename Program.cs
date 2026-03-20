using Shop_With_Full_Database;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
namespace Layered_Shop_Database
{

    internal class Program
    {

        static void Main(string[] args)
        {

          
                Shop shop = new Shop();
                shop.Start();


            
        }


    }

}

/*
 public string Name { get; set; }
use of this getter and setter
//Property access hogi direct Name se, na ke Name.get() ya Name.set() se
Student s = new Student();
s.Name = "Asim";   // setter call hota hai
Console.WriteLine(s.Name); // getter call hota hai


class Student
{   //private varible
    private string name;      // camelCase → private field
//Private Varible ka public getter and setter (In single Property)
    public string Name        // PascalCase → public property
    {
        get { return name; }
        set { name = value; }
    }
}

 */

