using System;
using System.Collections.Generic;
using System.Text;
using Use_Case_2.Models;

namespace Use_Case_2.Repositories
{
    public class RepairTaskRepository
    {
        private List<RepairTask> repairTasks = new List<RepairTask>();

        public void AddRepairTask(RepairTask repairTask)
        {
            repairTasks.Add(repairTask);
        }

        public List<RepairTask> GetAllRepairTasks()
        {
            return new List<RepairTask>(repairTasks);
        }
    }
}
