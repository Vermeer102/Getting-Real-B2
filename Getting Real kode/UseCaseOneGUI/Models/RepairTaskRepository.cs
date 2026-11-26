using System;
using System.Collections.Generic;
using System.Text;

namespace UseCaseOneGUI.Models
{
    public class RepairTaskRepository
    {
        private List<RepairTask> repairTasks = new List<RepairTask>();

        public void AddTasks(RepairTask repairTask)
        {
            repairTasks.Add(repairTask);
            
        }

        public List<RepairTask> GetAll()
        {
            return repairTasks;
        }
    }
}
