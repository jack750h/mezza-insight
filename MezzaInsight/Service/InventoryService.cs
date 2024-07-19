using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class InventoryService
    {
        private readonly InventoryRepo repo;

        public InventoryService()
        {
            repo = new InventoryRepo();
        }

        public List<PalletLocation> GetInventory()
        {
            return repo.GetInventory();
        }
    }
}
