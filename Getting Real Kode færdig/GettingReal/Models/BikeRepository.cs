using GettingReal.Exceptions;
using System.IO;

namespace GettingReal.Models
{
    public class BikeRepository : IBikeRepository
    {
        private List<Bike> bikes = new List<Bike>();
        //Adds new bike. Only adds if no bike with the same frame number exists.
        public void AddNewBikeToList(Bike bike)
        {
            foreach (Bike b in bikes)
            {
                if (b.FrameNumber == bike.FrameNumber)
                {
                    throw new BikeAlreadyExistsException(bike.FrameNumber);
                }
            }
            bikes.Add(bike);
            SaveToFile();
        }
        //Returns copy list of bikes.
        public List<Bike> GetAllBikesFromList()
        {
            List<Bike> copyOfList = new List<Bike>(bikes);
            return copyOfList;
        }
        //Finds bike with given frame number. Only works if bike with the frame number exists.
        public Bike GetBikeByFrameNumber(string frameNumber)
        {
            Bike? getBike = null;
            foreach (Bike b in bikes)
            {
                if (b.FrameNumber == frameNumber)
                {
                    getBike = b;
                    break;
                }
            }
            if (getBike == null)
            {
                throw new BikeNotFoundException(frameNumber);
            }
            return getBike;
        }
        //Saves all bikes in the file. The owner is saved as the phone number
        public void SaveToFile()
        {
            using (StreamWriter writer = new StreamWriter("bikes.txt"))
            {
                foreach (Bike b in bikes)
                {
                    writer.WriteLine($"{b.Brand};{b.Model};{b.Color};{b.FrameNumber};{b.OwnedBy.PhoneNumber}");
                }
            }
        }
        //The customers must be loaded first, so the owner can be found
        //[0] Brand [1] Model [2] Color [3] FrameNumber [4] PhoneNumber of the owner
        public void LoadFromFile(ICustomerRepository customerRepo)
        {
            if (File.Exists("bikes.txt"))
            {
                using (StreamReader reader = new StreamReader("bikes.txt"))
                {
                    string? line = reader.ReadLine();
                    while (line != null)
                    {
                        string[] parts = line.Split(';');
                        Customer owner = customerRepo.GetCustomerByPhoneNumber(parts[4]);
                        Bike bike = new Bike(parts[0], parts[1], parts[2], parts[3], owner);
                        bikes.Add(bike);
                        line = reader.ReadLine();
                    }
                }
            }
        }
    }
}
