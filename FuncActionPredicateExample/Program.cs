using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuncActionPredicateExample
{
    internal class Program
    {
        static int sum(int x, int y)
        {
            return x + y;
        }
        static int Calucaltion(string firstname,int a,double d,char c,float f,string second,int b,int cc)
        {
            int result = a + b+ Convert.ToInt32(d) + cc;
            return result;
        }
        static void consoleprint(int i)
        {
            Console.WriteLine(i);
        }
        static void ConsoleData(int a, int b, int c, int d, int e, int f, int g, int h, int i, int j, int k)
        {
            int result=a+b+c+d+e+f+g+h+i+j+k;
            Console.WriteLine(result);
        }
        static bool IsUpper(string str)
        {
            return str.Equals(str.ToUpper());
        }
        public static string DisplayCollege()
        {
            return "Jntucollege";
        }
        public static  string DisplayCollege1(string collegaeName)
        {
            return collegaeName;
        }
        static void Main(string[] args)
        {
            Func<int, int, int> add = sum;
            int result = add(1, 2);
            Console.WriteLine(result);
            //-------------singleparameter string method calling---
            Func<string, string> collegeDisplay = DisplayCollege1;
            string  finalcollegeResult = collegeDisplay("JNTU");
            Console.WriteLine(finalcollegeResult);
            //----------
            Func<string> coDisplay = DisplayCollege;
            string coDisplayResult = coDisplay();
            Console.WriteLine(coDisplayResult);

            //string firstname,int a,double d,char c,float f,string second,int b,int cc
            Func<string, int, double, char, float, string, int, int, int> fundata = Calucaltion;
            int result2 = fundata("hyd", 1, 10.6, 'c', 10f, "banglore", 77, 78);
            Console.WriteLine(result2);
            //------
            Action<int> printActionDelegate = consoleprint;
            printActionDelegate(10);

            Action<int, int, int, int, int, int, int, int, int, int, int> res = ConsoleData;
            res(1,2,3,4,5,6,7,8,9,10,11);

            Predicate<string> upperCheck = IsUpper;
            bool isresult = IsUpper("helloworld");
            Console.WriteLine(isresult);



        }
    }
}
