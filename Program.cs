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



            #endregion
        }
    }
}
