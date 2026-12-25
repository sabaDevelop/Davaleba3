using System.Threading.Tasks.Sources;

namespace davaleba3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            //1#
            int num = int.Parse(Console.ReadLine());
            List<int> luwi = [];
            List<int> kenti = [];
            for (int i = 1; i < num; i++)
            {
                if(i % 2 == 0)
                {
                    
                    luwi.Add(i);
                }
                else {
                    kenti.Add(i);
                }
            }
            Console.WriteLine("______________");
            Console.WriteLine("luwebi");
            foreach (int item in luwi)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("kentebi");
            foreach (int item in kenti)
            {
                Console.WriteLine(item);
            }
            */

            /*
            //#2
            var contacts = new Dictionary<string, int>();
            contacts.Add("Saba", 562315485);
            contacts.Add("Levani", 563214859);

            foreach (var contact in contacts)
            {
                Console.WriteLine($"Name: {contact.Key}, Number: {contact.Value}");
            }

            int question = 0;

            while (question != 4)
            {
                Console.WriteLine("choose action:");
                question = int.Parse(Console.ReadLine());
                if (question == 1)
                {
                    Console.WriteLine("enter name:");
                    string nameAdd = Console.ReadLine();
                    Console.WriteLine("enter number:");
                    int numberAdd = int.Parse(Console.ReadLine());
                    if (contacts.ContainsKey(nameAdd))
                    {
                        Console.WriteLine("this name already exists");
                    }
                    else
                    {
                        contacts.Add(nameAdd, numberAdd);
                    }
                }

                else if (question == 2)
                {
                    Console.WriteLine("enter name:");
                    string nameRemove = Console.ReadLine();
                    if (contacts.ContainsKey(nameRemove))
                    {
                        contacts.Remove(nameRemove);
                    }
                    else
                    {
                        Console.WriteLine("this name does not exist");
                    }
                }
                else if (question == 3)
                {
                    Console.WriteLine("enter name:");
                    string nameUpdate = Console.ReadLine();
                    if (contacts.ContainsKey(nameUpdate))
                    {
                        Console.WriteLine("enter number:");
                        int ques = int.Parse(Console.ReadLine());
                        contacts[nameUpdate] = ques;
                    }
                    else
                    {
                        Console.WriteLine("this name does not exist");
                    }
                }
                else if (question == 4)
                {
                    Console.WriteLine("goodbye!");
                }
                else
                {
                    Console.WriteLine("invalid action");
                }


                foreach (var contact in contacts)
                {
                    Console.WriteLine($"Name: {contact.Key}, Number: {contact.Value}");
                }
            }
            */

            /*
            //#3
            int n = int.Parse(Console.ReadLine());
            int[] numbers = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
            var groups = numbers.GroupBy(x => x);

            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Key} appears {group.Count()} times sum {group.Sum()}");
            }
            */


            //#4
            int[] scores = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int n = int.Parse(Console.ReadLine());

            var top = scores
                .OrderByDescending(x => x)
                .Take(n)
                .OrderBy(x => x);

            Console.WriteLine(top);


        }
    }
}
