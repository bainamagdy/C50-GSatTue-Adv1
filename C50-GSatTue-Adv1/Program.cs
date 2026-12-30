using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;

namespace C50_GSatTue_Adv1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Q1: What is a generic class? Why use generics?
            // Generics allow you to write interfaces, classes, and methods with type parameters that are specified when the code is used, not when the code is written.
            //We use generics because they provide better performance, code reusability, type safety, and cleaner code.



            #endregion
            #region Q2
            //What is a generic method? 
            //A generic method is a method that accepts a type parameter that is specified when the method is called, not when the method is defined.
            int x = 10;
            int y = 40;
            Swap<int>(ref x,ref  y);
            Console.WriteLine(x);
            Console.WriteLine(y);


            #endregion
            #region Q7
            //What is the 'struct' constraint? Write an example
            //T must be vlaue type  an example Where T: struct
            #endregion

            #region Q8

            //Q8: What is the 'class' constraint? Write an example.
            //T must be class type 


            #endregion

            #region Q9
            //Q9: What is the 'new()' constraint? Write an example.
            //T must have a public parameterless constructor 
            //an example 
            /*
             *  public static void Swap<T>(ref T num1, ref T num2) where T : new()
            {
            (num1, num2) = (num2, num1);

        }
             */

            #endregion


            #region Q10
            //Q10: What is the interface constraint? Write an example.
            //T must implement specific interface 
            //an example 
            /*
             *    public static T FindMax<T>(List<T> items) where T : IComparable<T>
        {
            if(items !=null) return items.Max();
            throw new ArgumentException();


        }
             */

            #endregion



        }
        //an example
        public static void Swap<T>(ref T num1, ref T num2) where T : struct
            {
            (num1, num2) = (num2, num1);

        }
        //an example of Q8
        /*
         * public static void Swap<T>(ref T num1, ref T num2) where T : Class
            {
            (num1, num2) = (num2, num1);

        }*/
        public static T FindMax<T>(List<T> items) where T : IComparable<T>
        {
            if(items !=null) return items.Max();
            throw new ArgumentException();


        }
    } 
}
