using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace contactPhonebook
{
    internal class Program
    {
        static void Main(string[] args)
        {
            filehandle f = new filehandle();
            f.diary();
        }
    }
}

class filehandle
{
    string path = "contactPhonebook.txt";

    public void diary()
    {
        while (true)
        {
            Console.WriteLine("1. Display contacts");
            Console.WriteLine("2. Add contact");
            Console.WriteLine("3. Edit contact");
            Console.WriteLine("4. Remove contact");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            string input = Console.ReadLine();
            int choice;
            bool validInput = int.TryParse(input, out choice);

            if (validInput == false)
            {
                Console.WriteLine("Invalid input, try again.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    display();
                    break;
                case 2:
                    add();
                    break;
                case 3:
                    edit();
                    break;
                case 4:
                    remove();
                    break;
                case 5:
                    Console.WriteLine("Exiting...");
                    return;
                default:
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }

    public void display()
    {
        if (File.Exists(path) == false || File.ReadAllLines(path).Length == 0)
        {
            Console.WriteLine("No contacts found.");
            return;
        }

        string[] store = File.ReadAllLines(path);
        Console.WriteLine("\n Contacts ");
        foreach (string s in store)
        {
            string[] contact = s.Split(',');
            if (contact.Length == 2)
            {
                Console.WriteLine("Name = " + contact[0] + " Number = " + contact[1]);
            }
        }
    }

    public void add()
    {
        Console.Write("Enter name ");
        string name = Console.ReadLine();
        Console.Write("Enter number ");
        string num = Console.ReadLine();

        using (StreamWriter str = new StreamWriter(path, true))
        {
            str.WriteLine(name + "," + num);
        }

        Console.WriteLine("Contact added successfully");
    }

    public void edit()
    {
        if (File.Exists(path) == false || File.ReadAllLines(path).Length == 0)
        {
            Console.WriteLine("No contacts to edit");
            return;
        }

        Console.Write("Enter the name of the contact to edit ");
        string oldName = Console.ReadLine();

        string[] store = File.ReadAllLines(path);
        bool found = false;

        for (int i = 0; i < store.Length; i++)
        {
            string[] contact = store[i].Split(',');
            if (contact[0] == oldName)
            {
                Console.Write("Enter new name: ");
                string newName = Console.ReadLine();
                Console.Write("Enter new number: ");
                string newNumber = Console.ReadLine();

                store[i] = newName + "," + newNumber;
                found = true;
                break;
            }
        }


        if (found == true)
        {
            File.WriteAllLines(path, store);
            Console.WriteLine("Contact edited successfully");
        }
        else
        {
            Console.WriteLine("Contact not found");
        }
    }

    public void remove()
    {
        if (File.Exists(path) == false || File.ReadAllLines(path).Length == 0)
        {
            Console.WriteLine("No contacts to remove");
            return;
        }

        Console.Write("Enter the name of the contact to remove: ");
        string nameToRemove = Console.ReadLine();

        string[] store = File.ReadAllLines(path);
        List<string> updated = new List<string>();
        bool found = false;

        foreach (string s in store)
        {
            string[] contact = s.Split(',');
            if (contact[0] != nameToRemove)
            {
                updated.Add(s);
            }
            else
            {
                found = true;
            }
        }


        if (found == true)
        {
            File.WriteAllLines(path, updated);
            Console.WriteLine("Contact removed successfully");
        }
        else
        {
            Console.WriteLine("Contact not found");
        }
    }
}
