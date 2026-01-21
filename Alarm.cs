namespace ConsoleApp12
{
    class Alarm
    {
        private string _code = "1234";

        public void OnDoorOpen()
        {
            Console.WriteLine("Введить код безпеки");
            string code = Console.ReadLine() ?? "";

            if (code == _code)
            {
                Console.WriteLine("Ласкаво просимо!");
            }
            else
            {
                Console.WriteLine("Викликаемо охорону!");
            }
        }
    }
}
