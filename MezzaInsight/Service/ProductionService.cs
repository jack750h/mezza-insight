using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class ProductionService
    {
        private readonly ProductionRepo repo;

        public ProductionService()
        {
            repo = new ProductionRepo();
        }

        #region Production
        public List<Production> GetProductionByDate(DateTime? startDate, DateTime? endDate)
        {
            return repo.GetProductionByDate(startDate, endDate);
        }

        #endregion
    }
}
