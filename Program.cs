using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using static System.Console;

namespace Arraysforchatbot
{
    internal class Program
    {
        static void Main(string[] args)
        {



            string[] keywords = { "software", "web", "array", "oop", "debugging" };

            string[] response = {"Software development is the process of designing, building, testing, and maintaining software applications.",
                "Web development focuses on building websites and web applications using technologies like HTML, CSS, JavaScript, and backend languages.",
                "An array is a data structure that stores multiple values of the same type in a single variable.",
                "OOP stands for Object-Oriented Programming. It uses concepts like classes, objects, inheritance, polymorphism, abstraction, and encapsulation.",
                "Debugging is the process of identifying and fixing errors or bugs in a program."};

            while (true)
            {
                WriteLine("Do you have any questions about Software Development? ");
                WriteLine("User: ");
                string question = ReadLine().ToLower();

                if (question == "exit")
                {
                    WriteLine("Later");
                }

                string[] splitted = question.Split(' ');

                //checking each and every word after split and comparing them to the given keywords
                bool found = true;

                foreach (string s in splitted)
                {
                    for (int i = 0; i < keywords.Length; i++)
                    {
                        if (s == keywords[i])
                        {
                            WriteLine($"Chatbot: {response[i]}");
                        }

                    }

                }
                if (!found)
                {
                    WriteLine("Sorry, I can't help you with that. Please rephrase or ask any software development related questions");

                }
            }
        }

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
    


