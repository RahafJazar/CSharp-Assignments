using session5Task2_GymManagementStudio;
using session5Task2_GymManagementStudio.Enums;
namespace ession5Task2_GymManagementStudio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Member member = new Member();
            bool isValid;

            /*------Member ID--------------*/
            
            int memberId;
            do

            {
                Console.WriteLine("Enter Member  ID : ");
                string? idInput = Console.ReadLine();
                isValid = int.TryParse(idInput, out   memberId) && memberId > 0 ;

            }
            while (!isValid);
            member.setID(memberId);

            /*------Member Name--------------*/
           
            string? nameInput;
            do

            {
                Console.WriteLine("Enter Member  Name : ");
                nameInput = Console.ReadLine();
                isValid = !string.IsNullOrEmpty(nameInput );
             

            }
            while (!isValid);
            member.Name = nameInput??"";

            /*------Member Age--------------*/

            int memberAge;
            do

            {
                Console.WriteLine("Enter Member  Age : ");
                string? ageInput = Console.ReadLine();
                isValid = int.TryParse(ageInput, out memberAge) &&( memberAge > 16 && memberAge<50);

            }
            while (!isValid);
            member.Age = memberAge;

            /*------Member Gender--------------*/

            string ?gender;
            Gender memberGender;
            do

            {
                Console.WriteLine("Enter Member Gender (Female/Male) : ");
                gender = Console.ReadLine();
                isValid = Enum.TryParse(gender, true, out memberGender);

            }
            while (!isValid);
            member.Gender_ =(Gender)memberGender;

            /*------Member Type--------------*/

            string ?type;
            MembershipType memberType;
            do

            {
                Console.WriteLine("Enter Member Type (Standard/Premium) : ");
                type = Console.ReadLine();
                isValid = Enum.TryParse(type, true, out memberType);

            }
            while (!isValid);
            member.MembershipType_ =(MembershipType)memberType;






            /****************Member Data ***********************/
            Console.Clear();
            Console.WriteLine("Member Class Data");
            Console.WriteLine("ID: " + member.getID());
            Console.WriteLine("Name: "+ member.Name);
            Console.WriteLine("Age: "+ member.Age);
            Console.WriteLine("Gender: "+ member.Gender_);
            Console.WriteLine("Type: "+ member.MembershipType_);
            Console.WriteLine("Price: "+ member.calculatPrice());
 

        }
    }
}
