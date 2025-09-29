
using System;
using System.Collections.Generic;
using System.Linq;

namespace InstaPay
{
    public class User
    {
        public string InstaPasswd { get; set; }
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string Pin { get; set; }
        public string BankName { get; set; }
        public double Balance { get; set; }
        public List<string> FavList { get; set; } = new List<string>();
    }

    public static class DataStore
    {
        public static List<User> Users = new List<User>();
        public static Dictionary<char, string> Companies = new Dictionary<char, string>();
        public static User CurrentUser = null;
    }

    public class Account
    {
        public User X { get; set; } = new User();

        public void Signup()
        {
            Console.Write("Name: ");
            var s = Console.ReadLine();
            Console.Write("Password: ");
            var p = Console.ReadLine();
            Console.Write("Phone Number: ");
            var h = Console.ReadLine();

            X.UserName = s;
            X.InstaPasswd = p;
            X.Phone = h;

            Console.WriteLine($"Hello {s}");
        }

        public bool Login()
        {
            Console.Write("User name: ");
            var s = Console.ReadLine();
            Console.Write("Password: ");
            var p = Console.ReadLine();
            Console.Write("Phone Number: ");
            var h = Console.ReadLine();

            var u = DataStore.Users.FirstOrDefault(x => x.UserName == s && x.InstaPasswd == p && x.Phone == h);
            if (u != null)
            {
                Console.WriteLine("successful login");
                DataStore.CurrentUser = u;
                return true;
            }
            Console.WriteLine("User not found, be sure name and password and phone number are correct");
            return false;
        }

        public void CardData(string bankName, string pin, double b)
        {
            X.Pin = pin;
            X.Balance = b;
            X.BankName = bankName;
            DataStore.CurrentUser = X;
            DataStore.Users.Add(X);
        }

        public void EditAccount(User x)
        {
            Console.Write("Enter Old Password: ");
            var o = Console.ReadLine();
            if (o == x.InstaPasswd)
            {
                Console.Write("Enter new password: ");
                var s = Console.ReadLine();
                Console.Write("Confirm password: ");
                var v = Console.ReadLine();
                if (s == v)
                {
                    var user = DataStore.Users.FirstOrDefault(u => u.InstaPasswd == o && u.UserName == x.UserName);
                    if (user != null)
                    {
                        user.InstaPasswd = s;
                        Console.WriteLine("Password changed");
                    }
                }
                else Console.WriteLine("Password not the same");
            }
            else
            {
                Console.WriteLine("Wrong old password");
            }
        }

        public void EditAccount(string ph, User x)
        {
            var user = DataStore.Users.FirstOrDefault(u => u.Phone == x.Phone && u.UserName == x.UserName);
            if (user != null)
            {
                user.Phone = ph;
                Console.WriteLine("Phone number changed");
            }
        }
    }

    public abstract class MyCards
    {
        public double Money { get; set; }
        public abstract void TransferMoney(User x);
        public abstract void LoadMoney(User x);
        public abstract void CheckBalance(User x);
        public abstract void PayBills(User x);
    }

    public class BankAccount : MyCards
    {
        public virtual double Cost => 0.05; // 5%

        public override void TransferMoney(User x)
        {
            Console.Write("Enter amount of money you want to transfer: ");
            if (!double.TryParse(Console.ReadLine(), out double money)) return;
            money = money + Cost * money;

            var storeUser = DataStore.Users.FirstOrDefault(u => u.Pin == x.Pin && u.InstaPasswd == x.InstaPasswd);
            if (storeUser != null)
            {
                x.Balance = storeUser.Balance;
            }

            if (x.Balance >= money)
            {
                Console.Write("Enter password: ");
                var password = Console.ReadLine();
                if (x.InstaPasswd == password)
                {
                    Console.Write("Enter card pin: ");
                    var pin = Console.ReadLine();
                    if (pin == x.Pin)
                    {
                        Console.WriteLine("     1   Use Favorite List");
                        Console.WriteLine("     2   Write User Name");
                        Console.Write("enter the number of your choice: ");
                        if (!int.TryParse(Console.ReadLine(), out int choice)) return;
                        if (choice == 1)
                        {
                            Console.WriteLine("User_Name");
                            foreach (var f in x.FavList) Console.WriteLine(f);
                            Console.Write("Enter user name of the receiver: ");
                            var username = Console.ReadLine();
                            var receiver = DataStore.Users.FirstOrDefault(u => u.UserName == username);
                            var sender = DataStore.Users.FirstOrDefault(u => u.UserName == x.UserName);
                            if (receiver == null || sender == null) Console.WriteLine("User not found");
                            else
                            {
                                receiver.Balance += money;
                                sender.Balance -= money;
                                Console.WriteLine("Successful Transaction Process");
                            }
                        }
                        else if (choice == 2)
                        {
                            Console.Write("Enter user name of the receiver: ");
                            var username = Console.ReadLine();
                            var receiver = DataStore.Users.FirstOrDefault(u => u.UserName == username);
                            var sender = DataStore.Users.FirstOrDefault(u => u.UserName == x.UserName);
                            if (receiver == null) Console.WriteLine("User not found");
                            else
                            {
                                receiver.Balance += money;
                                if (sender != null)
                                {
                                    sender.Balance -= money;
                                    Console.WriteLine($"Successful Transaction Process, Your balance is {sender.Balance}");
                                }
                            }
                        }
                    }
                    else Console.WriteLine("Wrong Pin, Try again !!!");
                }
                else Console.WriteLine("Wrong Password, Try again !!!");
            }
            else Console.WriteLine("You do not have enough money, Try to load money to your card");
        }

        public override void LoadMoney(User x)
        {
            Console.Write("Enter amount of money you want to load: ");
            if (!double.TryParse(Console.ReadLine(), out double money)) return;
            Console.Write("Enter password: ");
            var password = Console.ReadLine();
            if (x.InstaPasswd == password)
            {
                Console.Write("Enter card pin: ");
                var pin = Console.ReadLine();
                if (pin == x.Pin)
                {
                    var user = DataStore.Users.FirstOrDefault(u => u.Pin == x.Pin && u.InstaPasswd == x.InstaPasswd);
                    if (user != null)
                    {
                        user.Balance += money;
                        Console.WriteLine($"Successful Transaction Process, Your balance now is {user.Balance}");
                    }
                }
                else Console.WriteLine("Wrong Pin, Try again !!!");
            }
            else Console.WriteLine("Wrong Password, Try again !!!");
        }

        public override void PayBills(User x)
        {
            Console.Write("Enter amount of money you want to pay: ");
            if (!double.TryParse(Console.ReadLine(), out double money)) return;
            Console.Write("Enter password: ");
            var password = Console.ReadLine();
            if (x.InstaPasswd == password)
            {
                Console.Write("Enter card pin: ");
                var pin = Console.ReadLine();
                if (pin == x.Pin)
                {
                    var user = DataStore.Users.FirstOrDefault(u => u.Pin == x.Pin && u.InstaPasswd == x.InstaPasswd);
                    if (user != null)
                    {
                        if (user.Balance >= money)
                        {
                            user.Balance -= money;
                            Console.WriteLine("Thanks for paying for our services");
                        }
                        else Console.WriteLine("You do not have enough money, Try to load more money");
                    }
                }
                else Console.WriteLine("Wrong Pin, Try again !!!");
            }
            else Console.WriteLine("Wrong Password, Try again !!!");
        }

        public override void CheckBalance(User x)
        {
            var user = DataStore.Users.FirstOrDefault(u => u.UserName == x.UserName && u.InstaPasswd == x.InstaPasswd);
            if (user != null) Console.WriteLine($"Your balance is {user.Balance}");
        }
    }

    public class VisaCard : BankAccount { public override double Cost => 0.01; }
    public class MasterCard : BankAccount { public override double Cost => 0.02; }

    // --- EXPLICIT ENTRY POINT ---
    public class Program
    {
        public static void Main(string[] args)
        {
            // Put a small demo user so you can test Transfer/Load/Check flows without signup every time
            DataStore.Users.Clear();
            var demo = new User
            {
                UserName = "demo",
                InstaPasswd = "demo123",
                Phone = "01110000000",
                Pin = "0000",
                BankName = "DemoBank",
                Balance = 1000.0
            };
            DataStore.Users.Add(demo);
            DataStore.CurrentUser = demo;

            Console.WriteLine("InstaPay Console — Demo user inserted (user: demo / pass: demo123 / pin: 0000)");
            Console.WriteLine("If you want to sign up a new user, choose option 2 on the first menu.");
            Menu.Run();
        }
    }

    public static class Menu
    {
        static void Menu1()
        {
            Console.WriteLine("     1 login");
            Console.WriteLine("     2 sign up");
            Console.Write("enter the number of your choice: ");
        }

        static void Menu2()
        {
            Console.WriteLine();
            Console.WriteLine("     1   Check my balance");
            Console.WriteLine("     2   Transfer money to");
            Console.WriteLine("     3   Load money to me");
            Console.WriteLine("     4   Pay Bills");
            Console.WriteLine("     5   Favorite list");
            Console.WriteLine("     6   Edit account");
            Console.WriteLine("     7   logout");
            Console.WriteLine("     8   Exit");
            Console.WriteLine();
            Console.Write("enter the number of your choice: ");
        }

        static void Menu3()
        {
            Console.WriteLine();
            Console.WriteLine("     1   Bank Account");
            Console.WriteLine("     2   Visa Card");
            Console.WriteLine("     3   Master Card");
            Console.WriteLine();
            Console.Write("enter the number of your choice: ");
        }

        static void Menu4()
        {
            Console.WriteLine();
            Console.WriteLine("     1   Add user");
            Console.WriteLine("     2   Delete user");
            Console.WriteLine("     3   Print user");
            Console.WriteLine();
            Console.Write("enter the number of your choice: ");
        }

        public static void Run()
        {
            char[] CNames = { 'A', 'B', 'X', 'G', 'Y', 'M', 'Z', 'S', 'V', 'H' };
            string[] Code = { "789645", "026513", "798643", "162145", "357789", "032155", "541268", "789465", "321951", "547864" };
            for (int i = 0; i < CNames.Length; i++) DataStore.Companies[CNames[i]] = Code[i];

            while (true)
            {
                Menu1();
                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;
                var A1 = new Account();
                MyCards card = null;

                if (choice == 1)
                {
                    if (!A1.Login()) continue;
                }
                else if (choice == 2)
                {
                    A1.Signup();
                    Menu3();
                    if (!int.TryParse(Console.ReadLine(), out choice)) continue;
                    if (choice == 1) card = new BankAccount();
                    else if (choice == 2) card = new VisaCard();
                    else if (choice == 3) card = new MasterCard();

                    Console.Write("Enter Bank name: ");
                    var bankname = Console.ReadLine();
                    Console.Write("Enter pin: ");
                    var paypin = Console.ReadLine();
                    Console.Write("Enter balance: ");
                    if (!double.TryParse(Console.ReadLine(), out double bal)) bal = 0;
                    A1.CardData(bankname, paypin, bal);
                }

                bool exitApp = false;
                while (true)
                {
                    Menu2();
                    if (!int.TryParse(Console.ReadLine(), out choice)) continue;
                    var v = DataStore.CurrentUser;
                    if (choice == 1) card?.CheckBalance(v);
                    else if (choice == 2) card?.TransferMoney(v);
                    else if (choice == 3) card?.LoadMoney(v);
                    else if (choice == 4)
                    {
                        Console.WriteLine("Company      Code");
                        foreach (var kvp in DataStore.Companies) Console.WriteLine($"{kvp.Key}        {kvp.Value}");
                        Console.Write("Enter company name: ");
                        var s = Console.ReadLine();
                        Console.Write("Enter payment code: ");
                        var x = Console.ReadLine();
                        if (!string.IsNullOrEmpty(s) && DataStore.Companies.TryGetValue(s[0], out var code) && code == x) card?.PayBills(v);
                        else Console.WriteLine("Wrong Code or Company Name");
                    }
                    else if (choice == 5)
                    {
                        Menu4();
                        if (!int.TryParse(Console.ReadLine(), out choice)) continue;
                        if (choice == 1)
                        {
                            Console.Write("Enter user_name: ");
                            var s = Console.ReadLine();
                            DataStore.CurrentUser.FavList.Add(s);
                        }
                        else if (choice == 2)
                        {
                            Console.Write("Enter user_name: ");
                            var s = Console.ReadLine();
                            DataStore.CurrentUser.FavList.Remove(s);
                            Console.WriteLine("Delete is Done");
                        }
                        else if (choice == 3)
                        {
                            Console.WriteLine("User_Name");
                            foreach (var f in DataStore.CurrentUser.FavList) Console.WriteLine(f);
                        }
                    }
                    else if (choice == 6)
                    {
                        Console.WriteLine("Choose which do you want to change : \\n1 Password\\n2 Phone number");
                        if (!int.TryParse(Console.ReadLine(), out choice)) continue;
                        if (choice == 1) A1.EditAccount(DataStore.CurrentUser);
                        else if (choice == 2)
                        {
                            Console.Write("Enter new phone number: ");
                            var s = Console.ReadLine();
                            A1.EditAccount(s, DataStore.CurrentUser);
                        }
                    }
                    else if (choice == 7)
                    {
                        break; // logout
                    }
                    else if (choice == 8)
                    {
                        exitApp = true; break; // exit application
                    }
                }

                if (exitApp) break;
            }
        }
    }
}
