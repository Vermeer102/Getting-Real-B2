namespace GettingReal.Exceptions
{
    public class CustomerNotFoundException : Exception
    {
        //Exception to show no customer is found with the given phone number.
        //Used in GetCustomerByPhoneNumber() in the customer repository. The dialog catches it to find out if the customer is new.
        public CustomerNotFoundException(string phoneNumber) : base($"No customer exists with the phone number {phoneNumber}.")
        {
        }
    }
}
