using GettingReal.Enums;

namespace GettingReal.Models
{
    public interface IRepairTaskRepository
    {
        int GetNextCaseNumber();
        void AddNewRepairTaskToList(RepairTask repairTask);
        List<RepairTask> GetAllRepairTasks();
        void UpdateStatus(RepairTask repairTask, RepairStatus status);
        void SaveToFile();
        void LoadFromFile(IBikeRepository bikeRepo, ICoworkerRepository coworkerRepo);
    }
}
