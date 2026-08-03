using Microsoft.VisualBasic.FileIO;

namespace OOP_01
{
    internal class Program
    {
        static void Main()
        {
            #region Part 01: Theoretical Questions
            #region Q1) 
            #region a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

            // The change will only occur in the version because the struct is stored on the stack.

            #endregion

            #region b) What happens when a Customer variable is copied into another variable and one variable modifies the object

            // The change will occur in both variables because the class is stored on the heap and they refer to the same reference.

            #endregion
            #endregion

            #region Q2)
            #region a) Identify at least three problems with this design from an encapsulation perspective.

            /*
             * 
             1) Anyone can access the data.
             2) Anyone can modify the data.
             3) Anyone can make a copy of the data.
             *
             */
            #endregion

            #region b) How can private fields and public properties improve this design?

            /*
             * 
             1) Private fields can be used to hide the data from outside access.
             2) Public properties can be used to control access to the data.
             3) Public properties can be used to validate the data before it is set.
             *
             */

            #endregion

            #endregion

            #endregion

            #region Part 02: Practical
            #region Smart Delivery Management System
            #region 1)
            //Console.WriteLine("\t\tSmart Delivery Management System: \t\t");
            //string c , st;
            //int bdnum;
            //bool IsParsed;
            //do
            //{
            //    Console.Write("Enter the city: ");
            //    c = Console.ReadLine().Trim();
            //} while (string.IsNullOrEmpty(c));

            //do
            //{
            //    Console.Write("Enter the street: ");
            //    st = Console.ReadLine().Trim();
            //} while (string.IsNullOrEmpty(st));

            //do
            //{
            //    Console.Write("Enter the buildnumber: ");
            //    IsParsed = int.TryParse(Console.ReadLine(), out bdnum);
            //} while (!IsParsed || bdnum < 0);

            //DeliveryAddress DA = new DeliveryAddress(c, st, bdnum);

            //Console.Clear();
            //Console.WriteLine(DA.GetFullAddress(DA));

            //DeliveryAddress DA1 = new DeliveryAddress();
            //DA1 = DA;
            //DA1.City = "New City";
            //DA1.Street = "New Street";
            //DA1.BuildNumber = 9;
            //Console.WriteLine(DA1.GetFullAddress(DA1));

            #endregion

            #region 2)
            
            #endregion
            #endregion
            #endregion

            // للاسف معرفتش اكمل البرنامج لان فيه حاجات وقف قدامي ومعرفتش اوصلها
        }
    }
}
