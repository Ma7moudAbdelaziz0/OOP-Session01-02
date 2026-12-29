using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What is the difference between Method Overloading and Method Overriding?
            // Method Overloading multiple methods with the same name but different parameters (different type, number, or order of parameters). .
            // Method Overriding  provide a specific implementation of a method that is already defined in its superclass.

            //b) What is the difference between Static Binding and Dynamic Binding?
            // Static Binding  occurs at compile time. The method to be invoked is determined based on the reference type of the object.
            // Dynamic Binding occurs at runtime. The method to be invoked is determined based on the actual object type, not the reference type.
            #endregion

            #region Question2
            //a) What is the purpose of the sealed keyword when applied to a class?
            //  prevent a class from being inherited.

            //b) What is the difference between a sealed class and a sealed method?
            // A sealed class cannot be inherited, while a sealed method cannot be overridden in derived classes.

            //c) Can a sealed method be overridden? Why?
            // No, a sealed method cannot be overridden because it is explicitly marked as sealed
            #endregion



        }
    }
}
