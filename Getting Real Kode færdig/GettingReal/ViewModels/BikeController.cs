using GettingReal.Models;

namespace GettingReal.ViewModels
{
    public class BikeController
    {
        private readonly IBikeRepository bikeRepo;
        public BikeController(IBikeRepository bikeRepo)
        {
            this.bikeRepo = bikeRepo;
        }
        //Adds new bike to the list in the repository.
        public void RegisterBike(Customer ownedBy, string brand, string model, string frameNumber, string color)
        {
            bikeRepo.AddNewBikeToList(new Bike(brand, model, color, frameNumber, ownedBy));
        }
        //Returns a bike from the given frame number.
        public Bike GetBikeFromFrameNumber(string frameNumber)
        {
            return bikeRepo.GetBikeByFrameNumber(frameNumber);
        }
        //Returns a list of all bikes.
        public List<Bike> GetAllBikesFromList()
        {
            return bikeRepo.GetAllBikesFromList();
        }
    }
}
