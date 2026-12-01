namespace GettingReal.Models
{
    public interface IBikeRepository
    {
        void AddNewBikeToList(Bike bike);
        Bike GetBikeByFrameNumber(string frameNumber);
        List<Bike> GetAllBikesFromList();
        void SaveToFile();
        void LoadFromFile(ICustomerRepository customerRepo);
    }
}
