namespace WhileLoop_Demo
{
    public class Program
    {
         static void Main(string[] args)
        {

            Console.WriteLine("Enter the number of row for the pyramid: ");
            int numofRows;

            while(!int.TryParse(Console.ReadLine(), out numofRows) || numofRows <= 0)
            {
                Console.WriteLine("Please enter a valid number of rows greater than 0: ");
            }

            Console.WriteLine("\nPyramid: ");


            for (int i =1; i <= numofRows; i++)
            {
                for (int j = 1; j < numofRows; j++)
                {
                    Console.Write(" ");
                }
                
                for (int k = 1; k <= (2 * i - 1); k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();

            }
            Console.ReadKey();
               
                
                    
                
           






         }
    }
}
