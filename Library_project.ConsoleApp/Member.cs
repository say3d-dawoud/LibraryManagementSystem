using System.Text;

namespace Library_project.ConsoleApp
{
    internal class Member
    {
        private Dictionary<string, string> members = new Dictionary<string, string>();
        internal enum CheckResult
        {
            Add,
            Stop,
            Continue,
        }
        internal CheckResult Checking()
        {


            while (true)
            {
                Console.WriteLine("Do you have a user account y/n");
                char BeforeChecking = char.Parse(Console.ReadLine().ToLower());
                switch (BeforeChecking)
                {
                    case 'y':

                        Console.WriteLine("Enter the user name:");
                        string UsernameToCheck = Console.ReadLine();
                        Console.WriteLine("Enter the password");
                        string UserPasswordToCheck = Console.ReadLine();

                        if (members.ContainsValue(UserPasswordToCheck) == false || members.ContainsKey(UsernameToCheck) == false)
                        {

                            Console.WriteLine("User is not found");
                            break;




                        }
                        else if (members.ContainsValue(UserPasswordToCheck) && members.ContainsKey(UsernameToCheck))
                        {
                            return CheckResult.Continue;
                        }
                        break;

                    case 'n':

                        Console.WriteLine("Do you want to add a member? y/n");

                        char WetherToAdd = char.Parse(Console.ReadLine().ToLower());
                        if (WetherToAdd == 'y')

                        {

                            return CheckResult.Add;
                        }
                        else if (WetherToAdd == 'n')
                        {

                            return CheckResult.Stop;
                        }
                        else
                        {
                            Console.WriteLine("Invalid option");
                            break;
                        }



                    default: Console.WriteLine("Invalid option"); break;
                }
            }





        }

        internal bool AddMember()
        {
            while (true)
            {

                Console.WriteLine("Welcome to our library");
                Console.WriteLine("Enter the user name: ");
                string AddUserName = Console.ReadLine();
                if (members.ContainsKey(AddUserName)) { Console.WriteLine("Oops! This name is already taken"); return false; }
                Console.WriteLine("Enter the user password:\t\t the password must be at least 8 characters");
                string AddUserPassword = Console.ReadLine();
                Console.WriteLine(AddUserPassword.Length);

                if (AddUserPassword.Length <= 7)
                {
                    Console.WriteLine("The password must be at least 8 characters"); return false;
                }
                else if (AddUserPassword.Length > 7)
                {


                    members.Add(AddUserName, AddUserPassword);
                    Console.WriteLine($"The member has been added successfully and the member username is: {AddUserName} and their password is: {members[AddUserName]}");

                    return true;
                }




            }
        }

        internal void RemoveMember()
        {
            while (true)
            {
                Console.WriteLine("Enter the user name:");
                string UsernameToCheck = Console.ReadLine();
                Console.WriteLine("Enter the password");
                string UserPasswordToCheck = Console.ReadLine();
                if (members.ContainsKey(UsernameToCheck) == false || members.ContainsValue(UserPasswordToCheck) == false)
                {

                    Console.WriteLine("User is not found");
                    return;




                }
                else
                {
                    members.Remove(UsernameToCheck);
                    Console.WriteLine("The user has been deleted");
                    return;
                }
            }




        }
        public void SaveMemberData()
        {
            string path = "C:\\Users\\dawou\\source\\repos\\Library_project\\Library_project.ConsoleApp\\MembersData.txt";
            string backup = path + ".bak";

            if (File.Exists(backup))
                File.Delete(backup);

            if (File.Exists(path))
                File.Copy(path, backup);

            StringBuilder sb = new StringBuilder();
            foreach (var theMember in members)
            {
                sb.AppendLine("*******************************");
                sb.AppendLine($"user name is: {theMember.Key}");
                sb.AppendLine($"password is: {theMember.Value}");
                sb.AppendLine("*******************************");
            }

            File.WriteAllText(path, sb.ToString());
        }
        public void LoadMembers(string path)
        {
            members.Clear();
            if (!File.Exists(path)) return;

            string name = null;
            string password = null;
            bool insideBlock = false;

            foreach (string line in File.ReadAllLines(path))
            {
                string text = line.Trim();
                if (text == "") continue;

                if (text.StartsWith("*******************************"))
                {
                    if (!insideBlock)
                    {
                        name = null;
                        password = null;
                        insideBlock = true;
                    }
                    else
                    {
                        if (name != null && password != null)
                            members[name] = password;
                        insideBlock = false;
                    }
                    continue;
                }

                if (!insideBlock) continue;

                int index = text.IndexOf(':');
                if (index == -1) continue;

                string label = text.Substring(0, index);
                string value = text.Substring(index + 1).Trim();

                if (label.Contains("user name")) name = value;
                else if (label.Contains("password")) password = value;
            }
        }
    }
}

