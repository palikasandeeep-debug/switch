using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp90
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("enter fist number");
            //int fist =int.Parse(Console.ReadLine());
            //Console.WriteLine("enter second number");
            //int second=int.Parse(Console.ReadLine());
            //Console.WriteLine("enter ur option :");
            //Console.WriteLine("1-for addition,2-for subtraction,3-for multiplication,4-for divison");
            //int option=int.Parse(Console.ReadLine());


            //switch(option)
            //{
            //    case 1:
            //        int a= fist + second;
            //        Console.WriteLine("addition result is"+a);
            //        break;
            //    case 2:
            //        int b= fist-second;
            //        Console.WriteLine("subtraction result is" + b);
            //        break;
            //    case 3:

            //        int d = fist * second;

            //            Console.WriteLine("mul result is :" + d);


            //        break;

            //    case 4:
            //        if (second == 0)
            //        {
            //            Console.WriteLine("pls enter other then zero");
            //        }
            //        else
            //        {
            //            int c = fist / second;
            //            Console.WriteLine("division result is" + c);

            //        }
            //        break;
            //    default:
            //        Console.WriteLine("invalid option");
            //        break;
            //}
            //========================================

            //Console.WriteLine("enter custumer name");
            //string cname=Console.ReadLine();
            //Console.WriteLine("enter cutumer consumed units");
            //int cunits=int.Parse(Console.ReadLine());

            //Console.WriteLine("enter custmer type\n 1 for recidention,2 -for industiyal,3-for agricultural");
            //int ctype=int.Parse(Console.ReadLine());
            //switch(ctype)
            //{
            //    case 1:
            //        Console.WriteLine(cname + "total bill is" + cunits * 7);
            //        break;
            //    case 2:
            //        Console.WriteLine(cname+"total bill is"+cunits * 6);
            //        break;
            //    case 3:
            //        Console.WriteLine(cname+"total bill is"+cunits*0);
            //        break;
            //    case 4:
            //        Console.WriteLine("invalid input");
            //        break;



            //}
            //Console.WriteLine("enter customer name");
            //string cname = Console.ReadLine();
            //Console.WriteLine("enter customer puchesed items 1-for mobiles,2-for bags ,3 -for-laptop, 4-for kichen accentials");
            //int items = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter item price");
            //int price = int.Parse(Console.ReadLine());
            //switch (items)
            //{
            //    case 1:
            //        Console.WriteLine("u will get 40% discount on ur shoping");
            //        int dis = (price * 40) / 100;
            //        Console.WriteLine("tot bill is" + dis);
            //        break;
            //    case 2:
            //        Console.WriteLine("u will get discount 30%");
            //        int disc = (price * 30) / 100;
            //        Console.WriteLine("your total bill is" + disc);
            //        break;
            //    case 3:
            //        Console.WriteLine("you will get 20% discount");
            //        int disc2 = (price * 20) / 100;
            //        Console.WriteLine("your total bill is :" + disc2);
            //        break;
            //    case 4:
            //        Console.WriteLine("you will get 10% discount  on ur  bill");
            //        int disc3 = (price * 10) / 100;
            //        break;
            //    default:
            //        Console.WriteLine("sorry!you dont have any any discount ");
            //        break;
            //}
            //Console.WriteLine("enter year name");
            //int year=int.Parse(Console.ReadLine());
            //if (year % 4 == 0)
            //{
            //    Console.WriteLine(year + "is a leap year");
            //}
            //else
            //{
            //    Console.WriteLine(year + "is not leap year");

            //}
            //Console.WriteLine("how many star u want print");
            //int star=int.Parse(Console.ReadLine());
            //for(int i=0; i<=star; i++)
            //{
            //    for(int j=i;j<star;j++)
            //    {
            //        Console.Write("");
            //    }
            //    for(int k=0;k<i;k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();

            //}

            //Console.WriteLine("how many star u want print");
            //int star2 = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= star2; i++)
            //{
            //    for (int j = i; j < star2; j++)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int k = 0; k < (2 * i - 1); k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();

            //}
            //Console.WriteLine("how many star u want print");
            //int star2 = int.Parse(Console.ReadLine());
            //for (int i = star2; i >= 1; i--)
            //{
            //    for (int j = i; j < star2; j++)
            //    {
            //        Console.Write(" ");
            //    }
            //    for (int k = 0; k < (2 * i - 1); k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();

            //}

            // Console.WriteLine("well come to telangana");

            // Console.WriteLine("enter signal type\n 1-for red ,2-for GREEN,3-for orange");
            //int signal=int.Parse(Console.ReadLine());
            // switch(signal)
            // {
            //     case 1:
            //         Console.WriteLine("plese stop ");
            //         break;
            //     case 2:
            //         Console.WriteLine("plese check signal and go slow");
            //         break;
            //     case 3:
            //         Console.WriteLine("plse go");
            //         break;
            //     default:
            //         Console.WriteLine("invalid signal name");
            //         break;

            // }
            //Console.WriteLine("enter employee name");
            //string ename = Console.ReadLine();
            //Console.WriteLine("enter employee salary");
            //double sal = double.Parse(Console.ReadLine());
            //Console.WriteLine("enter employee bonace");
            //double bonace = double.Parse(Console.ReadLine());
            // natural numbers
            //Console.WriteLine("pls enter numbers");
            //int number=int.Parse(Console.ReadLine());
            //int sum = 0;
            //for (int i = 1; i <=number; i++)
            //{
            //    sum += i;

            //}
            //Console.WriteLine("sum of natural number is:"+sum);

            //===================================
            //Console.WriteLine("enter a number");
            //int num=int.Parse(Console.ReadLine());
            //int fact = 1;
            //for (int i = 1; i <= num; i++)
            //{
            //    fact *= i;
            //}
            //Console.WriteLine("fact is" + fact);


            //Console.ReadLine();
            //Console.WriteLine("enter a number");
            //int num = int.Parse(Console.ReadLine());
            //int ctr = 0;
            //for (int i = 1; i <= num; i++)
            //{
            //    if (num % i == 0)
            //        ctr++;
            //}
            //if (ctr == 2)
            //{
            //    Console.WriteLine(num + "is a prime number");
            //}
            //else
            //{
            //    Console.WriteLine(num + "is not a prime number");
            //}
            //===================================
            //Console.WriteLine("enter a name");
            //string name = Console.ReadLine();
            //for (int i = name.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(name[i]);
            //}
            //=======================================

            //Console.WriteLine("enter a number");
            //int num2 = int.Parse(Console.ReadLine());
            //int rev = 0;
            //while (num2 > 0)
            //{
            //    int digit = num2 % 10;
            //    rev = rev * 10 + digit;
            //    num2 /= 10;

            //}
            //Console.WriteLine(rev);
            Console.WriteLine("enter ur size");
            int size=int.Parse(Console.ReadLine()); 
            int[] arr= new int[size];
            Console.WriteLine("enter eliments into array");
            for (int i = 0; i < arr.Length; i++)
            {
                string input= Console.ReadLine();
                if(input==" ")
                {
                    arr[i] = 0;
                    

                }
                else
                {
                    arr[i] = int.Parse(input);
                }
              
      
            }
            Console.WriteLine("array numbers are");
            for (int i = 0; i < arr.Length; i++)
            { 
                Console.WriteLine(arr[i]);
            }


        }
    }
}
 