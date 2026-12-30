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
            //T must be class type ,allow only refrence types


            #endregion

            #region Q9
            //Q9: What is the 'new()' constraint? Write an example.
            //T must have a public parameterless constructor ,allow creatin of new T inside the generic type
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


            #region Q11
            //Q11: What is the base class constraint? Write an example.
            // T or its drived types must inherit from base class



            #endregion

            #region Q13
            //Q13: What does the 'default' keyword do in generics?
            //The 'default(T) keyword returns the default value for type T:
            // - Reference types (class, interface, string, etc.): returns null
            // - Numeric value types (int, double, etc.): returns 0
            // - bool: returns false
            // - char: returns '\0'
            // - Nullable value types (e.g. int?): returns null
            // - Structs: returns an instance with all fields set to their own default values
            #endregion

            #region Q15
            //Q15: What is covariance? Explain the 'out' keyword.
            //Covariance allows you to use a more derived (more specific) type than originally specified for a generic type parameter.
            //Example:
            /*
             * public interface IProducer<out T>
             * {
             *     T Produce();
             * }
             *
             * IProducer<string> stringProducer = ...;
             * IProducer<object> objectProducer = stringProducer; // Allowed because of 'out'
             */
            #endregion

            #region Q16
            //Q16: What is contravariance? Explain the 'in' keyword.
            //Contravariance allows you to use a less derived (more general/base) type than originally specified for a generic type parameter.
            //The 'in' keyword marks a generic type parameter as contravariant in interfaces and delegates (not classes or structs).
            //Example:
            /*
             * public interface IConsumer<in T>
             * {
             *     void Consume(T item);
             * }
             *
             * IConsumer<object> objectConsumer = ...;
             * IConsumer<string> stringConsumer = objectConsumer; // Allowed because of 'in'
             */
            #endregion

            #region Q17
            //Q17: What is the difference between covariance and contravariance?
            // - Covariance (out): uses a more derived type (e.g., IEnumerable<string> -> IEnumerable<object>); T is only for output (return types).
            // - Contravariance (in): uses a less derived/base type (e.g., IComparer<object> -> IComparer<string>); T is only for input (method parameters).
            // - Direction: covariance preserves the inheritance direction; contravariance reverses it.
            #endregion

            #region Q18
            //Q18: How do static members work in generic types?
            //Static members in generic types belong to each constructed generic type separately, not to all generic types.
            #endregion

            #region Q19
            //Q19: How can you inherit from a generic class?
            //You can inherit from a generic class by specifying the type parameter when inheriting from it.
            //You can also inherit while keeping the class generic:
            /*
             * public class BaseGeneric<T> { }
             *
             * // 1. Specifying the type parameter:
             * public class IntChild : BaseGeneric<int> { }
             *
             * // 2. Keeping the class generic:
             * public class GenericChild<T> : BaseGeneric<T> { }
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
