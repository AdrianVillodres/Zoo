namespace ZooApp.Library
{
    public class Utils
    {
        public int GiveANumber(ref int num, string inputMsg, string errorMsg)
        {
            bool verify = false;

            while (!verify)
            {
                Console.WriteLine(inputMsg);
                try
                {
                    num = Int32.Parse(Console.ReadLine());
                }
                catch (OverflowException)
                {
                    Console.WriteLine(errorMsg);
                }
                catch (Exception)
                {
                    Console.WriteLine(errorMsg);
                }

                if (num > 0) verify = true;
            }
            return num;
        }
    }
}
