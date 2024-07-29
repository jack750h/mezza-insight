using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class InventoryRepo
    {
        private readonly DataAccess db;

        public InventoryRepo()
        {
            db = new DataAccess();
        }

        public List<PalletLocation> GetInventory()
        {
            List<PalletLocation> info = new List<PalletLocation>();

            DataTable dt = db.GetData("spGetInventory");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePalletLocationObj(row));
            }

            return info;
        }

        private static PalletLocation PopulatePalletLocationObj(DataRow row)
        {
            return new PalletLocation
            {
                PalletLocationID = Convert.ToInt32(row["PalletLocationID"]),
                PalletNumber = row["PalletNumber"].ToString(),
                LocationID = Convert.ToInt32(row["LocationID"]),
                LocationName = Convert.ToInt32(row["LocationID"]).ToString() + " - " + row["LocationDescription"].ToString(),
                ScanDateTime = row["ScanDateTime"].ToString(),
                DeleteFlag = Convert.ToBoolean(row["DeleteFlag"]),
                DeleteReason = row["DeleteReason"].ToString()
            };
        }
    }
}
