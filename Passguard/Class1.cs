using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static string userFile = @"C:\Users\DELL\OneDrive\Desktop\Mini_Project\Secure_Password_Manager.txt";
    static string adminFile = @"C:\Users\DELL\OneDrive\Desktop\Mini_Project\Admin.txt";

    // Simple XOR encryption (for mini project)
    static string EncryptDecrypt(string text)
    {
        char key = 'K';
        StringBuilder result = new StringBuilder();

        foreach (char c in text)
            result.Append((char)(c ^ key));

        return result.ToString();
    }

    static string HashPassword(string password)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }

    static bool IsValidUsername(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
            return false;

        foreach (char c in name)
            if (!char.IsLetterOrDigit(c) && c != '.' && c != '_' && c != '-')
                return false;

        return true;
    }

    static bool IsValidAppName(string app)
    {
        if (string.IsNullOrWhiteSpace(app) || app.Length < 2)
            return false;

        foreach (char c in app)
            if (!char.IsLetterOrDigit(c) && c != ' ')
                return false;

        return true;
    }

    static bool IsValidPassword(string pwd)
    {
        return !string.IsNullOrWhiteSpace(pwd) && pwd.Length >= 4 && !pwd.Contains(" ");
    }

    static bool EntryExists(string username, string app)
    {
        if (!File.Exists(userFile)) return false;

        foreach (string line in File.ReadAllLines(userFile))
        {
            string[] parts = line.Split(':');
            if (parts.Length == 3 && parts[0] == username && parts[1] == app)
                return true;
        }
        return false;
    }

    // ---------------- ADMIN MODE ----------------
    static void AdminMode()
    {
        Console.Write("Enter admin password: ");
        string adminPwd = Console.ReadLine();

        if (!File.Exists(adminFile) ||
            HashPassword(adminPwd) != File.ReadAllText(adminFile))
        {
            Console.WriteLine("Wrong admin password.");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n--- ADMIN MODE ---");
            Console.WriteLine("1. Show users");
            Console.WriteLine("2. Retrieve password");
            Console.WriteLine("3. Delete entry");
            Console.WriteLine("4. Update password");
            Console.WriteLine("0. Exit");

            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            if (choice == "1")
            {
                if (new FileInfo(userFile).Length == 0)
                {
                    Console.WriteLine("No records found.");
                    continue;
                }

                foreach (string line in File.ReadAllLines(userFile))
                {
                    string[] p = line.Split(':');
                    if (p.Length == 3)
                        Console.WriteLine($"{p[0]} ({p[1]})");
                }
            }

            else if (choice == "2")
            {
                Console.Write("Username: ");
                string u = Console.ReadLine();

                Console.Write("App: ");
                string a = Console.ReadLine();

                bool found = false;
                foreach (string line in File.ReadAllLines(userFile))
                {
                    string[] p = line.Split(':');
                    if (p.Length == 3 && p[0] == u && p[1] == a)
                    {
                        Console.WriteLine("Password: " + EncryptDecrypt(p[2]));
                        found = true;
                        break;
                    }
                }
                if (!found) Console.WriteLine("Entry not found.");
            }

            else if (choice == "3")
            {
                Console.Write("Username: ");
                string u = Console.ReadLine();

                Console.Write("App: ");
                string a = Console.ReadLine();

                var lines = File.ReadAllLines(userFile);
                using (StreamWriter sw = new StreamWriter(userFile))
                {
                    foreach (string line in lines)
                    {
                        string[] p = line.Split(':');
                        if (p.Length == 3 && p[0] == u && p[1] == a)
                            continue;
                        sw.WriteLine(line);
                    }
                }
                Console.WriteLine("Entry deleted (if existed).");
            }

            else if (choice == "4")
            {
                Console.Write("Username: ");
                string u = Console.ReadLine();

                Console.Write("App: ");
                string a = Console.ReadLine();

                Console.Write("New Password: ");
                string newPwd = Console.ReadLine();

                var lines = File.ReadAllLines(userFile);
                using (StreamWriter sw = new StreamWriter(userFile))
                {
                    foreach (string line in lines)
                    {
                        string[] p = line.Split(':');
                        if (p.Length == 3 && p[0] == u && p[1] == a)
                            sw.WriteLine($"{u}:{a}:{EncryptDecrypt(newPwd)}");
                        else
                            sw.WriteLine(line);
                    }
                }
                Console.WriteLine("Password updated.");
            }
        }
    }

    // ---------------- USER MODE ----------------
    static void UserMode()
    {
        Console.Write("Username: ");
        string user = Console.ReadLine();

        Console.Write("App name: ");
        string app = Console.ReadLine();

        if (EntryExists(user, app))
        {
            Console.WriteLine("Entry already exists.");
            return;
        }

        Console.Write("Password: ");
        string pwd = Console.ReadLine();

        using (StreamWriter sw = new StreamWriter(userFile, true))
            sw.WriteLine($"{user}:{app}:{EncryptDecrypt(pwd)}");

        Console.WriteLine("Account saved.");
    }

    static void Main()
    {
        if (!File.Exists(adminFile))
        {
            Console.Write("Create admin password: ");
            File.WriteAllText(adminFile, HashPassword(Console.ReadLine()));
            Console.WriteLine("Admin password set.");
        }

        if (!File.Exists(userFile))
            File.Create(userFile).Close();

        while (true)
        {
            Console.WriteLine("\n1. User\n2. Admin\n3. Exit");
            Console.Write("Choice: ");
            string c = Console.ReadLine();

            if (c == "1") UserMode();
            else if (c == "2") AdminMode();
            else if (c == "3") break;
        }
    }
}
