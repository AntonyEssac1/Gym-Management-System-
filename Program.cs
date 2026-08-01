using System.ComponentModel.Design;
using System.Reflection;
using System.Threading.Channels;
using System.Xml.Linq;

namespace gymManagementSystem
{
    internal class Program
    {
        static string GetID(string? id) {
            bool istrue;
          do
            {
                Console.WriteLine("Enter the 9-digit ID , The ID must not start with 0 :  ");
                 id = Console.ReadLine();

                if (id != null && id.Length == 9 && id.All(char.IsDigit) && !id.StartsWith("0"))
                {
                    istrue = true;
                }
                else
                {
                    Console.WriteLine("Your Input Is Invalid, Try Again !");
                    istrue = false;
                }

            } while (istrue != true);
            return id;

            
        }

        static string  GetName(string? name  )
        {
            bool istrue;

            do
            {

                Console.WriteLine("Enter Your Name : ");
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name) || name.Any(char.IsDigit))
                {
                    Console.WriteLine("Invalid Input Try Again !");
                    istrue = false;
                }
                else
                {
                    istrue = true;
                }


            } while (istrue != true);
            return name;

        }
        

        static int GetAge (int Age)
        {
            bool istrue;
            int age = 0;
            do
            {
                Console.WriteLine("Enter An Age between 16 and 50. ");
                int.TryParse(Console.ReadLine(), out  age);

                if (age < 16 || age > 50)
                {
                    Console.WriteLine("Invalid Input. Please Enter An Age Between 16 And 50.!");
                    istrue = false;
                }
                else {
                    istrue = true;
                 }
             
               
                
              

            } while (!istrue);
            return age;


        }

        static GenderEnum GetGender()
        {

            bool isTrue;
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

                    isTrue = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again!");
                    isTrue = false;
                }




            } while (!isTrue);
            return gender;
        }
        

        static MembershipType getMembershipType()
        {
            bool isTrue = false;
            do
            {
                Console.WriteLine("choice Your Membership Type : ");
                Console.WriteLine(" 1- Standard ");
                Console.WriteLine(" 2- Premium ");

               if ( int.TryParse(Console.ReadLine(), out int choiceing))
                {
                    if (choiceing is 1 or 2)
                    {
                        isTrue = true;
     
                        return choiceing switch
                        {
                            1 => MembershipType.Standard,
                            2 => MembershipType.Premium
                        };
 

                    }
                  

                }

                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
             


            } while (!isTrue);
            return MembershipType.Standard;
        }

       

            static void Main(string[] args)
        {
            string? id = GetID(null);
            string? name = GetName(null);
            int age = GetAge(0);
            GenderEnum gender = GetGender();
            MembershipType member = getMembershipType();



            Console.WriteLine("\n========== Member Information ==========\n");
            Console.WriteLine("--------------------------");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine("--------------------------");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine("--------------------------");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine("--------------------------");
            Console.WriteLine($"Gender: {gender}");
            Console.WriteLine("--------------------------");
            Console.WriteLine($"Membership: {member}");
            Console.WriteLine("--------------------------");
                
            int membershipPrice = 0;
            if (member == MembershipType.Standard)
                membershipPrice = 500;
            else if (member == MembershipType.Premium)
                membershipPrice = 700;
            Console.WriteLine($"Membership Price Is: {membershipPrice} $");
            Console.WriteLine("--------------------------");




        }
    }
}
