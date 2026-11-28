using System;
using System.Collections.Generic;
using System.Text;
using Use_Case_2.Models;
using Use_Case_2.Repositories;

namespace Use_Case_2.Controllers
{
    public class RepairTaskController
    {

        private RepairTaskRepository repairTaskRepository;

        public RepairTaskController(RepairTaskRepository repairTaskRepository)
        {
            this.repairTaskRepository = repairTaskRepository;
        }

        public void RegisterRepairTask(Bike bike, Customer customer, DateTime dropOffDate, string description)
        {
            RepairTask repairTask = new RepairTask(bike, customer);

            repairTask.DropOffDate = dropOffDate;
            repairTask.Description = description;

            repairTaskRepository.AddRepairTask(repairTask);
        }

        public List<RepairTask> GetAllRepairTasks()
        {
            return repairTaskRepository.GetAllRepairTasks();
        }
    }
}
