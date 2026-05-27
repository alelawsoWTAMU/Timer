namespace Timer
{
    class Program
    {
        public static void Main(String[] args)
        {
            var now = DateTime.Now;

             var today = "08-29-2024 ";
             var start = "5:45:00 PM";
             var end = "5:50:00 PM";
             var concatStart = DateTime.Parse(today + start);
             var concatEnd = DateTime.Parse(today + end);

             if (now > concatStart && now < concatEnd)
             {
                 Console.WriteLine("True");
             }
             else
             {
                 Console.WriteLine("False");
             }

        }
    }
}
