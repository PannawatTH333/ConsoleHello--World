namespace ConsoleHello__World
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = " ";
            int height = 0;
            string gender = "";

            Console.WriteLine("Hello, World!");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("Please, input you full name (Eng) :");
                name = Console.ReadLine();

                bool hasNumber = false;
                foreach (char c in name)
                {
                    if (char.IsDigit(c))
                    {
                        hasNumber = true;
                        break;
                    }
                }
                if (!string.IsNullOrWhiteSpace(name) && !hasNumber)
                    break;

                Console.WriteLine("Invalid name, please try again.\n");
            }

            Console.WriteLine("Hello, Welcome " + name);

            while (true)
            {
                Console.WriteLine("Please, full you height(cm) : ");
                if (int.TryParse(Console.ReadLine(), out height) && height > 0)
                {
                    break;
                }
                Console.WriteLine("Invalid height, please enter a number.\n");
            }

            int weight = height - 100;

            while (true)
            {
                Console.WriteLine("Please, your gendre(M/F) : ");
                gender = Console.ReadLine().Trim().ToUpper(); //.Trim() ลบช่องเว้นวรรคซ้ายขวา  .ToUpper()แก้ให้เป็นพิมใหญ่
                if (gender == "M" || gender == "F")
                    break;

                Console.WriteLine("Invalid gender, please enter M or F.\n");
            }

            if (gender == "M")
            {
                weight = height - 100;
            }
            else if (gender == "F")
            {
                weight = height - 110;
            }


            //Console.WriteLine("Welcome :" + name);
            Console.WriteLine("You ideal weight is " + weight.ToString());

            Console.WriteLine();
            Console.WriteLine("Press any key to end Program");
            //Console.Write("My Hometown is ");
            //Console.Write("Udonthani,");
            //Console.WriteLine("Thailand");
            Console.ReadKey();
        }
    }
    
}
