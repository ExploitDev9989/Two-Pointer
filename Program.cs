namespace Two_Pointer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your desired word:");
            char [] input = Console.ReadLine().ToCharArray();
            int left = 0;
            int right = input.Length - 1;

            while (left < right)
            {
                char temp = input[left];
                input[left] = input[right];
                input[right] = temp;
                left++;
                right--;
            }
            Console.WriteLine("Reversed word: " + new string(input));
        }
    }
}
