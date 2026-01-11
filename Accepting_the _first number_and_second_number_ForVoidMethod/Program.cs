using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accepting_the__first_number_and_second_number_ForVoidMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {//for reading the data from command prompt fallow this way
            Console.WriteLine("enter your firstnumber");
            //by default Console.ReadLine()  reading the data from the commandprompt with string format;
            //int firstnumber = int.Parse("15");//by deafult whatever given the data in the comandprompt in string format.
            int firstnumber =int.Parse(Console.ReadLine());//here convert that string to int format by using int.parse() method 
            Console.WriteLine("enter your secondnumber");
            int lastnumber=int.Parse(Console.ReadLine());
            myclass objectname=new myclass();
            objectname.Add(firstnumber, lastnumber);//dynamic way of reading the data from command prompt and passing to method
            //objectname.Add(10,20);//hardcoding the value.or directly assign some dummy data
            objectname.displaydata();
        }
    }
}
