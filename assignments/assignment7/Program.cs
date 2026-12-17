namespace assignment7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Part1_01
            Console.WriteLine("\nPart1- Q1");
            //q01
            Console.WriteLine("""
                
                (((((((((((A))))))))))))))
                ###Method Overloading : 
                duplicate same method (name and return type ) but with different parameters   
                ###MethodOverriding:
                When child inherit from parent same method with different oimplementation using override & virtuals kewyword 
                
                
                """);
            Console.WriteLine("""
                (((((((((((B))))))))))))))
                ###static binding (early binding)  : 
                 method selection happened at compile time (*ex:Method hiding(new)) that  implement  the reference type 
                ###dynamic binding (late binding)  : 
                 method selection happened at run time (*ex:Method override(virtual at parent & override at child )) that  implement  the  actual object type  

                """);
            Console.WriteLine("\nPart1- Q2");
            //q02 
            Console.WriteLine("""
                (((((((((((A))))))))))))))
                ###Sealed Kewyword
                Prevents other classes from inheriting from it. 
                Example: sealed class Parent { }

                """);
            Console.WriteLine("""
                (((((((((((B))))))))))))))
                ###Sealed Kewyword
                sealed class → No Inheritance. 
                sealed override → No More Overriding.
                """);
            #endregion



            #region Part2

            #endregion
        }
    }
}
