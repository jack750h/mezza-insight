using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class ProductionRepo
    {
        private readonly DataAccess db;

        public ProductionRepo()
        {
            db = new DataAccess();
        }

        #region Production

        public List<Production> GetProductionByDate(DateTime? startDate, DateTime? endDate)
        {
            List<Production> info = new List<Production>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionByDate", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }


        private static Production PopulateProductionObj(DataRow row)
        {
            return new Production
            {
                SerialNo = row["SerialNo"].ToString(),
                BatchNo = row["BatchNo"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                PackDate = row["PackDate"].ToString(),
                BBD = row["BBD"].ToString(),
                GrossWgt = Convert.ToDecimal(row["GrossWgt"]),
                TareWgt = Convert.ToDecimal(row["TareWgt"]),
                NetWgt = Convert.ToDecimal(row["NetWgt"]),
                RecDateTime = row["RecDateTime"].ToString(),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                DeviceName = row["DeviceName"].ToString()

            };
        }
        #endregion
    }
}
