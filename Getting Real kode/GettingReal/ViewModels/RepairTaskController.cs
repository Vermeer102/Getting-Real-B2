using System;
using System.Collections.Generic;
using System.Text;
using GettingReal.Models;

namespace GettingReal.ViewModels
{
    public class RepairTaskController
    {
        private RepairTaskRepository repairTaskRepository;

        public RepairTaskController(RepairTaskRepository repository)
        {
            repairTaskRepository = repository;
        }

        public void RegisterRepairTask(Bike bike, Customer customer, DateTime dropOffDate, string description)
        {
            RepairTask repairtask = new RepairTask(bike, customer);

            repairtask.DropOffDate = dropOffDate;
            repairtask.Description = description;

            repairTaskRepository.AddTasks(repairtask);
        }
        
        public List<RepairTask> GetAllRepairTasks()
        {
            return repairTaskRepository.GetAll();
        }


    }
}
