namespace ConsoleApp12
{
    internal class Program
    {
        public delegate void TestDelegate(int x);

        static void TestMethod(int x)
        {
            Console.WriteLine(x);
        }

        static void TestMethod2(int x)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(x);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public delegate double CalcDelegate(double x, double y);

        
        static double Sum(double x, double y)
        {
            Console.WriteLine("Sum");
            return x + y;
        }

        static double Substract(double x, double y)
        {
            Console.WriteLine("Substract");
            return x - y;
        }

        public delegate bool BoolDelegate(int x);

        
        public delegate void MyEventHendler(string message);
        public static event MyEventHendler Event;

        static void EventHandlerMethod(string message)
        {
            Console.WriteLine(message);
        }

        static void OnButtonClick(object sender, EventArgs e)
        {
            Console.WriteLine($"Button clicked! {sender.GetType()}");
        }

        static void Main(string[] args)
        {
            Func<int, int, int> add = (x, y) => x + y;

             Console.WriteLine(add(10, 12));

            Predicate<int> predicate = (x) => x > 0;

            Button button = new Button();
            button.Click += OnButtonClick;

            Door door = new Door();
            Alarm alarm = new Alarm();

            door.doorDelegate += alarm.OnDoorOpen;
            door.OnDoorOpen += Door_OnDoorOpen;

            door.doorDelegate.Invoke();
            //door.OnDoorOpen.Invoke(); помилка - не можна  викликати за межами класу
            //door.OnDoorOpen = null; помилка - не можна обнулити за межами класу

            door.OnDoorOpen += alarm.OnDoorOpen;

            door.OpenDoor();

            door.OnDoorOpen -= alarm.OnDoorOpen;

            Event += EventHandlerMethod;

            Event.Invoke("Event happend");
            Event("Event hppend!");

            int[] numbers = { 1, 2, 3, 4, 5 };

            int[] filteredNumders = numbers.Where((num) => num > 3).ToArray();

            foreach (int num in filteredNumders)
            {
                Console.WriteLine(num);
            }

            BoolDelegate bd = delegate (int x) { return x % 2 == 0; };
            bd += (x) => x % 2 != 0;

            CalcDelegate cd = Sum;
            cd += Substract;

            Console.WriteLine(cd(10, 12));

            foreach (var del in cd.GetInvocationList())
            {
                Console.WriteLine(del.DynamicInvoke(10, 12));
            }

            TestDelegate td = TestMethod;

            td += TestMethod;

            td.Invoke(10);

            td(12);
        }

        private static void Door_OnDoorOpen()
        {
            throw new NotImplementedException();
        }
    }
}
