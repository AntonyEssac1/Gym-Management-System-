

namespace gymManagementSystem
{
    internal class Program
    {
        static string GetID() {
            bool  isInputValid = false;
            string? id;
          do
            {
                Console.WriteLine("Enter the 9-digit ID , The ID must not start with 0 :  ");
                 id = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(id) && id.Length == 9 && id.All(char.IsDigit) && !id.StartsWith("0"))
                {
                    isInputValid = true;
                }
                else
                {
                    Console.WriteLine("Your Input Is Invalid, Try Again !");
                    isInputValid = false;
                }

            } while (!isInputValid);
            return id;

            
        }

        static string  GetName()
        {
            bool isInputValid;
            string name;

            do
            {

                Console.WriteLine("Enter Your Name : ");
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name) || name.Any(char.IsDigit))
                {
                    Console.WriteLine("Invalid Input Try Again !");
                    isInputValid = false;
                }
                else
                    isInputValid = true;

            } while (!isInputValid);
            return name;

        }


        static int GetAge()
        {
            bool isInputValid = false;
            int age = 0;

            do
            {
                Console.Write("Enter an age between 16 and 50: ");

                if (!int.TryParse(Console.ReadLine(), out age))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                if (age < 16 || age > 50)
                {
                    Console.WriteLine("Age must be between 16 and 50.");
                    continue;
                }

                isInputValid = true;

            } while (!isInputValid);

            return age;
        }

        static GenderEnum GetGender()
        {

            bool isInputValid;
            GenderEnum gender = GenderEnum.Male;
           do
            {
                Console.WriteLine("choice Your Gender : ");
                Console.WriteLine("1- Male");
                Console.WriteLine("2- Female");

                if (int.TryParse(Console.ReadLine(), out int choice) &&
                    Enum.IsDefined(typeof(GenderEnum), choice))
                {
                    gender = choice switch
                    {
                        1 => GenderEnum.Male,
                        2 => GenderEnum.Female
                        
                    };

                    isInputValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again!");
                    isInputValid = false;
                }




            } while (!isInputValid);
            return gender;
        }
        

        static MembershipType GetMembershipType()
        {
            while (true)
            {
                Console.WriteLine("choice Your Membership Type : ");
                Console.WriteLine(" 1- Standard ");
                Console.WriteLine(" 2- Premium ");

               if ( int.TryParse(Console.ReadLine(), out int choice ) && (choice is 1 or 2))
                {      
                        return choice switch
                        {
                            1 => MembershipType.Standard,
                            2 => MembershipType.Premium
                        }; 

                }
               
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");

            }


        }


        static void PrintLine()
        {
            Console.WriteLine("---------------------------------");
        }
       

            static void Main(string[] args)
        {
            string? id = GetID();
            string? name = GetName();
            int age = GetAge();
            GenderEnum gender = GetGender();
            MembershipType member = GetMembershipType(); 



            Console.WriteLine("\n========== Member Information ==========\n");
            PrintLine();
            Console.WriteLine($"ID: {id}");
            PrintLine();
            Console.WriteLine($"Name: {name}");
            PrintLine();
            Console.WriteLine($"Age: {age}");
            PrintLine();
            Console.WriteLine($"Gender: {gender}");
            PrintLine();
            Console.WriteLine($"Membership: {member}");
            PrintLine();

            int membershipPrice = member == MembershipType.Standard ? 500 : 700;
        
            Console.WriteLine($"Membership Price Is: {membershipPrice}$");
            PrintLine();



        }
    }
}
