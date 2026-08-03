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
        }
    }
}
