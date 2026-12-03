using assignment4.Enums;

namespace assignment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nQ1");
            #region 01
            //it will give syntax error because the "private" access  modiifiers  is accessible only inside class itself m so bk will not see it 
            Book bk = new Book();
            //bk.Password; ----> syntax error 
            #endregion
            Console.WriteLine("\nQ2");
            #region  02
            //yes , it will print because "internal" access modifier is accessible inside the project 
            Console.WriteLine(" copiesInStock : "+bk.CopiesInStock);
            #endregion
            Console.WriteLine("\nQ3");
            #region  03
            //yes , it will print because "public" access modifier is accessible inside the solution  
            Console.WriteLine(" Title : "+bk.Title);
            #endregion
            Console.WriteLine("\nQ4");
            #region  04  
            Console.WriteLine(" Genre : "+bk.genre);
            #endregion
            Console.WriteLine("\nQ5");
            #region  05  
            Console.WriteLine(" Genre Fiction: " + ((int)Genre.Fiction)); 
            Console.WriteLine(" Genre NonFiction: " + ((int)Genre.NonFiction)); 
            Console.WriteLine(" Genre Science: " + ((int)Genre.Science));
            #endregion
            Console.WriteLine("\nQ6");
            #region  06   
            int genreNumber = 1;
            Genre genFromInt = Enum.IsDefined<Genre>((Genre)genreNumber)?(Genre)genreNumber :Genre.Other;
            Console.WriteLine("cast 1 to Genre is : "+ genFromInt);
            #endregion
            Console.WriteLine("\nQ7");
            #region  07   
            Genre gen = Genre.Fiction;
            Console.WriteLine("Gen is  : " + gen.ToString());
            #endregion
            Console.WriteLine("\nQ8");
            #region  08  
            string genreText = "Science";
            Enum.TryParse<Genre>(genreText, true, out Genre gen_);
            Console.WriteLine(gen_);
            #endregion
            Console.WriteLine("\nQ9");
            #region  09  
            string genreText2 = "Mystery";
            bool  isGenre =Enum.TryParse<Genre>(genreText2, true, out Genre  gen2_);
            Console.WriteLine(isGenre?gen2_:"Unkown Genre");
            #endregion
         
        }
    }
}
