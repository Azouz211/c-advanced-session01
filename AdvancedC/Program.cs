using AdvancedC.Generics;
using System.ComponentModel;

namespace AdvancedC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            /*
             * Generic Class is a class that can be used with any data type 
             * it allows you to create a class that can work with different data types without having to write multiple versions of the same class.
             * 
             * - we use Generics to create classes, methods, and data structures that can work with any data type.
             * - better performance because it avoids boxing and unboxing of value types.
             * - type safety because it allows you to specify the data type that a class or method can work with.
             * - code reusability because it allows you to create a single class or method that can work with multiple data types.
             */

            #endregion

            #region Q2

            /*
             * Generic class added 
             */
            #endregion

            #region Q3

            /*
             * class can have more than one type of parameter
             */
            #endregion

            #region Q4
            /*
             * a class can have a generic method that can work with any data type.
             * and no need to make the whole class generic if we only need a method to be generic.
             * improves code reusability and reduces code duplication.
             * 
             * 
             * 
             */
            //Container<int> test = new(5, 10);
            //test.swap();


            #endregion

            #region Q5
            /*
             * done 
             * 
             */


            #endregion

            #region Q6
            /*
             * 
             *  generic intrface allows you to define a contract for a set of methods and properties that can work with any data type.
             *  any class that implements the interface must provide an implementation for the methods and properties defined in the interface.
             *  generic interface promots code reusability and reduces code duplication.
             *  and it enables strong typing across implementations .
             */

            #endregion

            #region Q7
            /*
             * 
             * Struct Constraints allow only value types to be used as type parameters for a generic class or method.
             * Ref types are not allowed.
             * 
             */

            //Container<string> test = new("Ali", "ahmed");  // This will cause a compile-time error because string is a reference type and does not satisfy the struct constraint.
            //Container<int> test = new(5, 10);  // This is valid because int is a value type and satisfies the struct constraint.


            #endregion

            #region Q8

            /*
             * 
             * Class Constraints allow only Ref types to be used as type parameters for a generic class or method.
             * Value types are not allowed.
             * 
             */

            //Container<string> test = new("Ali", "ahmed");  // Valid because string is a reference type and satisfies the class constraint.
            //Container<int> test = new(5, 10);  // Not valid because int is a value type and does not satisfy the class constraint.

            #endregion

            #region Q9

            /*
             *  The new() constraint requires that the type parameter must have a public parameterless constructor.
             *  it allows you to create instances of the type parameter using the new operator.
             * 
             */

            #endregion

            #region Q10

            /*
             * Interface constraints allow you to specify that the type parameter must implement a specific interface.
             */
            #endregion

            #region Q11 

            /*
             * base class constraint (where T : BaseClass) restricts a type parameter T so that any argument supplied for it must be BaseClass itself or a class that inherits from it.
             */
            #endregion

            #region Q12 
            /*
             * You can combine multiple constraints to further restrict the types.
             * the order of constraints is important. The where clause must come after the type parameter list and before any other constraints.
             * 
             */

            #endregion

            #region Q13

            /*
             * 
             */
            //SafeList<int> safeList = new();
            //safeList.add(1);
            //safeList.add(2);
            //safeList.add(3);
            //Console.WriteLine(safeList.GetAt(10));

            #endregion

            #region Q14
            /*
             *  //SafeList<int> safeList = new();
            //safeList.add(1);
            //safeList.add(2);
            //safeList.add(3);
            //Console.WriteLine(safeList.GetAt(10));
             * 
             */
            #endregion

            #region Q15
            /*
             * covariance lets you use a more derived (more specific) type than originally specified on a generic interface or delegate.
             * The out keyword declares a generic type parameter as covariant, enforcing that the type is only used in output positions (such as return types), never as a method input.
             */
            #endregion

            #region Q16

            /*
             * contravariance lets you use a less derived (more general / base) type than originally specified on a generic interface or delegate.
             * The in keyword declares a generic type parameter as contravariant, enforcing that the type is only used in input positions (such as method parameters), never as a return type.
             */
            #endregion

            #region Q17

            /*
             * Covariance (out): Preserves inheritance (Dog → Animal). Safe when producing/returning values only (e.g., IEnumerable<out T>, Func<out TResult>).
             *
             * Contravariance (in T): Reverses inheritance (Animal → Dog). Safe when consuming/accepting values only (e.g., Action<in T>, IComparer<in T>).
             * 
             * 
             */

            #endregion

            #region Q18
            /*
             * static members on a generic type are not shared across all closed types—each distinct closed generic type
             * gets its own separate copy of static fields, static properties, static events, and static constructors.
             * 
             */
            #endregion

        }
    }
        
    }
