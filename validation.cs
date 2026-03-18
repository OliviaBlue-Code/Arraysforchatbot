using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using static System.Console;
namespace Arraysforchatbot
{
    internal class validation
    {

    

    public void val()
        {
            WriteLine("Please Enter Your Name");
            string name = ReadLine();

            while (true)
            {
                if (String.IsNullOrWhiteSpace(name)) //this string is a class and after the . is a method
                {
                    WriteLine("This field for username cannot be empty");
                    name = ReadLine();
                    continue;
                }

                if (name.Length < 4)
                {
                    WriteLine("Name should be more than two characters long");
                    name = ReadLine();
                    continue;
                }

                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$")) //remember @ is a vipertin and helps pass special charaters. This tells the user to add only letters and no numbers 
                {
                    WriteLine("Name cannot have numbers or special  characters. Please use alphabets");
                    name = ReadLine();
                    continue;
                }
                break;
            }

            WriteLine($"Hello {name}, How can I help you?");
        }

    }
    }

