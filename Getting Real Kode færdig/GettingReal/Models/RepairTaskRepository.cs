using GettingReal.Enums;
using System.IO;

namespace GettingReal.Models
{
    public class RepairTaskRepository : IRepairTaskRepository
    {
        private List<RepairTask> repairTasks = new List<RepairTask>();
        //Adds a repair task to the list.
        public void AddNewRepairTaskToList(RepairTask repairTask)
        {
            repairTasks.Add(repairTask);
            SaveToFile();
        }
        //Returns a copy of the current list of repair tasks.
        public List<RepairTask> GetAllRepairTasks()
        {
            List<RepairTask> copyOfList = new List<RepairTask>(repairTasks);
            return copyOfList;
        }
        //Gets the next case number, by comparing to highest case number given so far.
        public int GetNextCaseNumber()
        {
            int highestCaseNumber = 1000;
            foreach (RepairTask r in repairTasks)
            {
                if (r.CaseNumber > highestCaseNumber)
                {
                    highestCaseNumber = r.CaseNumber;
                }
            }
            return highestCaseNumber + 1;
        }
        //Changes the status and saves the file
        public void UpdateStatus(RepairTask repairTask, RepairStatus status)
        {
            repairTask.Status = status;
            SaveToFile();
        }
        //Saves all repair tasks in the file
        public void SaveToFile()
        {
            using (StreamWriter writer = new StreamWriter("repairTasks.txt"))
            {
                foreach (RepairTask r in repairTasks)
                {
                    writer.WriteLine($"{r.CaseNumber};{r.Description};{r.TaskBike.FrameNumber};{r.CreatedBy.CoworkerId};{r.DateOfCreation};{(int)r.Status}");
                }
            }
        }
        //The bikes must be loaded first, so the bike can be found
        //[0] CaseNumber [1] Description [2] FrameNumber [3] CoworkerId [4] DateOfCreation [5] Status
        public void LoadFromFile(IBikeRepository bikeRepo, ICoworkerRepository coworkerRepo)
        {
            if (File.Exists("repairTasks.txt"))
            {
                using (StreamReader reader = new StreamReader("repairTasks.txt"))
                {
                    string? line = reader.ReadLine();
                    while (line != null)
                    {
                        string[] parts = line.Split(';');
                        Bike bike = bikeRepo.GetBikeByFrameNumber(parts[2]);
                        Coworker createdBy = coworkerRepo.GetCoworker(int.Parse(parts[3]));
                        RepairTask repairTask = new RepairTask(int.Parse(parts[0]), parts[1], bike, createdBy, DateTime.Parse(parts[4]));
                        repairTask.Status = (RepairStatus)int.Parse(parts[5]);
                        repairTasks.Add(repairTask);
                        line = reader.ReadLine();
                    }
                }
            }
        }
    }
}
