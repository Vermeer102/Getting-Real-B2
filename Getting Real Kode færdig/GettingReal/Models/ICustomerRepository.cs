namespace GettingReal.Models
{
    public interface ICustomerRepository
    {
        int Count { get; }
        int GetNextCustomerId();
        void AddCustomerToList(Customer customer);
        Customer GetCustomerByPhoneNumber(string phoneNumber);
        List<Customer> GetAllCustomers();
        void SaveToFile();
        void LoadFromFile(ICoworkerRepository coworkerRepo);
    }
}
