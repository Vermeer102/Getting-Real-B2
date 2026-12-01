using GettingReal.Enums;
using GettingReal.Models;

namespace GettingReal.ViewModels
{
    public class RepairTaskController
    {
        private readonly IRepairTaskRepository repairTaskRepo;
        public RepairTaskController(IRepairTaskRepository repairTaskRepo)
        {
            this.repairTaskRepo = repairTaskRepo;
        }
        //Adds new repair task to the list in the repair task repository.
        public void RegisterRepairTask(Bike bike, string description, Coworker createdBy)
        {
            int caseNumber = repairTaskRepo.GetNextCaseNumber();
            repairTaskRepo.AddNewRepairTaskToList(new RepairTask(caseNumber, description, bike, createdBy));
        }
        //Returns a list of all repair tasks.
        public List<RepairTask> GetAllRepairTasks()
        {
            return repairTaskRepo.GetAllRepairTasks();
        }
        //Changes the status of the repair task.
        public void UpdateStatus(RepairTask repairTask, RepairStatus status)
        {
            repairTaskRepo.UpdateStatus(repairTask, status);
        }
    }
}
