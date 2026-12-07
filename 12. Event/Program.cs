namespace _12._Event
{
    internal class Program
    {
        #region delegate novleri
        //public delegate void MyDel1(int n);
        //public delegate void MyDel2();
        //public delegate int MyDel3();
        //public delegate int MyDel4(int n);
        /*
         hazir 3 delegate var 
        1. Action - void type parametrli ve ya parametrsiz 
            delegatedir
        public delegate void Action();
        public delegate void Action(int n);
        2. Func - returnable, parametrli ve ya 
            parametrsiz delegate
        public delegate string Action();
        public delegate int Action(int n);
        public delegate double Action(int n1, int n2);
        3. Predicate - bool type parametrli ve ya parametrsiz 
            delegate
        public delegate bool Action();
        public delegate bool Action(int n);
        public delegate bool Action(string n);
         */
        #endregion

        #region Action(void)
        //static void Main(string[] args)
        //{
        //    //Action action1 = SayHello;
        //    //action1 += SayHello;
        //    //action1.Invoke();

        //    // parametrli ucun
        //    Action<string> action2 = SayHello2;
        //    action2 += SayHello2;
        //    action2.Invoke("Step");

        //}
        //public static void SayHello()
        //{
        //    Console.WriteLine("Hello");
        //}

        //public static void SayHello2(string? name)
        //{
        //    Console.WriteLine($"Hello {name}");
        //}
        #endregion

        #region Func(returnable)
        //static void Main(string[] args)
        //{
        //    Func<int, int, double> func1 = Divide;
        //    // en sonuncu yazilan onun return typedir
        //    func1 += Divide;
        //    foreach (var item in func1.GetInvocationList())
        //    {
        //        Console.WriteLine(item.DynamicInvoke(1, 1)); 
        //    }

        //    Func<string> func2 = GetData;
        //    func2 += GetData;
        //    foreach (var item in func2.GetInvocationList())
        //    {
        //        Console.WriteLine(item.DynamicInvoke());
        //    }
        //}
        //public static double Divide(int n1, int n2)
        //{
        //    return (double)n1 / n2;
        //}

        //public static string GetData()
        //{
        //    return "Hello";
        //}
        #endregion

        #region Predicate(bool)
        //static void Main(string[] args)
        //{
        //    Predicate<int> predicate1 = IsEven;
        //    predicate1 += IsEven;
        //    foreach (var item in predicate1.GetInvocationList())
        //    {
        //        Console.WriteLine(item.DynamicInvoke(6)); 
        //    }
        //}

        //public static bool IsEven(int number)
        //{
        //    return number % 2 == 0;
        //}
        #endregion

        #region Event

        /*
         event arxada delegate isledir encapsulyasiya olunmus delegatedir 
        = overloadi yoxdur += ve -= var
        sadece oz classi daxilinde invoke etmek olur

        event ozu avtomatik ise dusur, cagirilmir
         */
        //static void Main(string[] args)
        //{
        //    // Event olmadan
        //    //Car car = new Car();
        //    //car.startAction = Started;
        //    //car.startAction += Welcome;
        //    //car.startAction += StartEngine;

        //    //car.startAction.Invoke();

        //    // Event ile
        //    Car car = new Car();
        //    //car.StartEvent = Started; // eventde = overloadi yoxdur
        //    car.StartEvent += Started;
        //    car.StartEvent += StartEngine;
        //    car.StartEvent += Welcome;

        //    //car.StartEvent.Invoke();
        //    car.Start();
        //}


        //public static void StartEngine()
        //{
        //    Console.WriteLine("engine started");
        //}
        //public static void Started()
        //{
        //    Console.WriteLine("car started");
        //}
        //public static void Welcome ()
        //{
        //    Console.WriteLine("Welcome");
        //}
        #endregion

        static void Main(string[] args)
        {
            // event arxafa observer pattern isledir
            var youtube = new Platform("youtube");
            var facebook = new Platform("facebook");
            var telegram = new Platform("telegram");
            var linkedin = new Platform("linkedin");

            NotificationSystem notify = new NotificationSystem();
            while (true)
            {
                Console.Write("1. YouTube\n2. Facebook\n3. Telegram\n4. LinkedIn\n0. SendMessage\nChoice: ");
                int.TryParse(Console.ReadLine(), out int choice);

                switch (choice)
                {
                    case 1:
                        ToggleSubscribe(youtube, notify);
                        break;
                    case 2:
                        ToggleSubscribe(facebook, notify);
                        break;
                    case 3:
                        ToggleSubscribe(telegram, notify);
                        break;
                    case 4:
                        ToggleSubscribe(linkedin, notify);
                        break;
                    case 0:
                        notify.SendMessage("You have a new message!");
                        break;
                    default:
                        Console.WriteLine("Wrong input");
                        break;
                }
            }
        }

        static void ToggleSubscribe(Platform platform, NotificationSystem notify)
        {
            if (platform.IsSubscribed)
            {
                platform.IsSubscribed = false;
                notify.OnNotify -= platform.SendMessage;
            }

            else
            {
                platform.IsSubscribed = true;
                notify.OnNotify += platform.SendMessage;
            }
        }
    }

    public class Platform
    {
        public Platform(string? name)
        {
            Name = name;
        }

        public string? Name { get; set; }
        public bool IsSubscribed { get; set; } = false;

        public void SendMessage(string message)
        {
            Console.WriteLine($"{Name}: {message}");
        }
    }

    public class NotificationSystem
    {
        public delegate void Notify(string message);
        public event Notify? OnNotify;

        public void SendMessage(string message)
        {
            OnNotify?.Invoke(message);
        }
    }

    //public class Car
    //{
    //    public Action startAction; // void type parametrsiz delegate
    //}
    //public class Car
    //{
    //    public event Action? StartEvent;

    //    public void Start()
    //    {
    //        StartEvent?.Invoke();
    //    }
    //}
}
