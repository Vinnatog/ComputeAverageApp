using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputeAverageApp
{
    internal class Program
    {
        static void Main(string[] args)
        {


            while (true)
            {
                double total = 0;
                Console.WriteLine("Enter 5  grades separated by new line: ");
                
                    for (int i = 1; i <= 5; i++)
                    {
                        double grades = Convert.ToDouble(Console.ReadLine());
                        total += grades;

                    }
                    double average = total / 5;
                    double Round = Math.Round(average);
                Console.WriteLine("=============================================");
                    Console.WriteLine($"The Average is {average} and round off to {Round}");
                    Console.Write("Do you want to try again? -> ");
                    String choice = Console.ReadLine();
                    if(choice.Equals("Yes")|| choice.Equals("yes")|| choice.Equals("YES"))
                    {
                        continue;
                    }else if(choice.Equals("No")|| choice.Equals("no")|| choice.Equals("NO"))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("\nThankyou!!!");
                    }
                }
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }

