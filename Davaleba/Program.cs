namespace Davaleba
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////////////////////
            /// ////////////////// 1. 

            //for(int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine("Hello, World!");
            //}


            ////////////////////
            ////////////////////// 2.

            //for (int i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine(i);
            //}

            ////////////////////
            ///////////////////// 3.

            //for (int i = 5;i > 0;i--)
            //{
            //    Console.WriteLine(i);
            //}


            ////////////////////
            ///////////////////// 4.

            //for (int i = 0;i < 20;i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}


            ////////////////////
            ///////////////////// 5.

            //int sum = 0;
            //for (int i = 1;i <= 10;i++)
            //{
            //    sum += i;

            //}
            //Console.WriteLine(sum);


            ////////////////////
            ///////////////////// 6.

            //int count = 0;
            //for (int i = 1;i <= 100;i++)
            //{
            //    count++;
            //}
            //Console.WriteLine(count);


            ////////////////////
            ///////////////////// 7.

            //Console.WriteLine("Enter a number:");
            //int num = Convert.ToInt32(Console.ReadLine());

            //for (int i = 0;i < 5;i++)
            //{
            //    Console.WriteLine(num);
            //}


            ////////////////////
            ///////////////////// 8.

            //Console.WriteLine("Enter a number:");
            //int num = Convert.ToInt32(Console.ReadLine());

            //for (int i = 1; i<= num;i++)
            //{
            //    Console.WriteLine(i);
            //}

            ////////////////////
            ///////////////////// 9.


            //Console.WriteLine("Enter a number:");
            //double num = Convert.ToDouble(Console.ReadLine());

            //for (double i = 0; i <= num;i++) {
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}


            ////////////////////
            ///////////////////// 10.
            

            double count = 0;

            while (true)
            {
                int userNum = Convert.ToInt32(Console.ReadLine());
                    
                if(userNum == 0)
                {
                    
                    break;
                }

                count++;
            }
            Console.WriteLine(count);


        }
    }
}
