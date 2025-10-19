using System;

namespace Assignment6A
{
    class Program
    {
        
        
        public static  string ConvertToDecimal(float input1, float input2, float input3)
        {

            float reddecimal = input1 / 255;
            float greendecimal = input2 / 255;
            float bluedecimal = input3 / 255;

            string results = "New color is red=" + reddecimal + ", green=" + greendecimal + ", blue=" + bluedecimal;



            return results;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a red value (0-255) : ");
            int redvalue = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a green value (0-255) : ");
            int greenvalue = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a blue value (0-255) : ");
            int bluevalue = Convert.ToInt32(Console.ReadLine());
         string final =   ConvertToDecimal(redvalue, greenvalue, bluevalue);
            Console.WriteLine(final);
        }
    }
}
