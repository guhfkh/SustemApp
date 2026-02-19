namespace SustemApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //NativeMethods.Beep(200, 200);

            //NativeMethods.printf("print params: %i %i", __arglist(100, 7));

            //NativeMethods.MessageBox(new nint(0), "hello", "T", 4);

            //NativeMethods.PrintLineFormat("\n %i, %s", __arglist(5, "asldf"));

            // 1
            NativeMethods.MessageBoxA(new nint(0), "Hello, World!", "What?", 16);
            int numComputer = 0;
            // 2
            while (true)
            {

                Console.WriteLine("MENU - 1. PLAY 2. EXIT");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        numComputer = 50;
                        NativeMethods.MessageBoxA(new nint(0), "print num 0-100", "What?", 1);
                        int num = Convert.ToInt32(Console.ReadLine());
                        bool bigOrLess;
                        while (true)
                        {
                            NativeMethods.MessageBoxA(new nint(0), $"computer num = {numComputer}", "What?", 1);
                            if (numComputer == num) { NativeMethods.MessageBoxA(new nint(0), "I win", "What?", 1); break; }

                            NativeMethods.MessageBoxA(new nint(0), "big(false) or less(true)", "What?", 1);
                            bigOrLess = Convert.ToBoolean(Console.ReadLine());
                            if (bigOrLess)
                            {
                                numComputer = numComputer / 2;
                            }
                            else
                            {
                                numComputer = (int)(numComputer * 1.5);
                            }
                        }
                        break;
                    case 2:
                        return;

                }
            }
        }
    }
}
