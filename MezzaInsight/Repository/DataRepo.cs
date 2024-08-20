using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using Types;

namespace Repository
{
    public class DataRepo
    {
        private readonly DataAccess db;

        public DataRepo()
        {
            db = new DataAccess();
        }


        public List<Recipe> GetRecipes()
        {
            List<Recipe> info = new List<Recipe>();

            DataTable dt = db.GetData("spGetAPIRecipes");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRecipeObj(row));
            }

            return info;
        }

        public List<RecipeIngredient> GetRecipeIngredients()
        {
            List<RecipeIngredient> info = new List<RecipeIngredient>();

            DataTable dt = db.GetData("spGetAPIRecipeIngredients");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateRecipeIngredientObj(row));
            }

            return info;
        }

        public List<Pallet> GetPallets()
        {
            List<Pallet> info = new List<Pallet>();

            DataTable dt = db.GetData("spGetAPIPallets");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePalletObj(row));
            }

            return info;
        }

        public List<PalletLocation> GetPalletLocations()
        {
            List<PalletLocation> info = new List<PalletLocation>();

            DataTable dt = db.GetData("spGetAPIPalletLocations");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePalletLocationObj(row));
            }

            return info;
        }

        public bool InsertConsumption(Consumption info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 50, info.BatchNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@PalletNumber", SqlDbType.VarChar, 50, info.PalletNumber, ParameterDirection.Input),
                new ParmStruct("@UnitQuantity", SqlDbType.Decimal, 0, info.UnitQuantity, ParameterDirection.Input),
                new ParmStruct("@Unit", SqlDbType.Int, 0, info.Unit, ParameterDirection.Input),
                new ParmStruct("@DateTime", SqlDbType.VarChar, 0, info.DateTime, ParameterDirection.Input)
            };

            return db.SendData("spInsertAPIConsumption", parms) > 0;
        }

        public bool InsertPalletLocation(PalletLocation info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@PalletLocationID", SqlDbType.Int, 0, info.PalletLocationID, ParameterDirection.Input),
                new ParmStruct("@PalletNumber", SqlDbType.VarChar, 50, info.PalletNumber, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@ScanDateTime", SqlDbType.VarChar, 200, info.ScanDateTime, ParameterDirection.Input),
                new ParmStruct("@DeleteFlag", SqlDbType.Bit, 0, info.DeleteFlag, ParameterDirection.Input),
                new ParmStruct("@DeleteReason", SqlDbType.VarChar, 200, info.DeleteReason, ParameterDirection.Input)
            };

            return db.SendData("spInsertAPIPalletLocation", parms) > 0;
        }

        public bool InsertBatchTracking(BatchTracking info, DateTime start)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@BatchNumber", SqlDbType.VarChar, 50, info.BatchNumber, ParameterDirection.Input),
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@FinishedScanning", SqlDbType.Bit, 0, info.FinishedScanning, ParameterDirection.Input),
                new ParmStruct("@FinishedProduction", SqlDbType.Bit, 0, info.FinishedPackaging, ParameterDirection.Input),
                new ParmStruct("@StartDateTime", SqlDbType.DateTime, 0, start, ParameterDirection.Input)
            };

            return db.SendData("spUpsertBatchTracking", parms) > 0;
        }

        private static Pallet PopulatePalletObj(DataRow row)
        {
            return new Pallet
            {
                PalletNumber = row["PalletNumber"].ToString(),
                LotNumber = row["LotNumber"].ToString(),
                SupplierID = Convert.ToInt32(row["SupplierID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                CaseQuantity = Convert.ToInt32(row["CaseQuantity"]),
                UnitsPerCase = Convert.ToInt32(row["UnitsPerCase"]),
                UnitQuantity = Convert.ToInt32(row["UnitQuantity"]),
                GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                TareWeight = Convert.ToDecimal(row["TareWeight"]),
                Unit = row["Unit"].ToString(),
                NetWeight = Convert.ToDecimal(row["NetWeight"]),
                PalletStatus = Convert.ToInt32(row["PalletStatus"]),
                RecordDateTime = Convert.ToDateTime(row["RecordDateTime"]),
                InsertDateTime = Convert.ToDateTime(row["InsertDateTime"]),
                DeviceID = Convert.ToInt32(row["DeviceID"])
            };
        }

        private static PalletLocation PopulatePalletLocationObj(DataRow row)
        {
            return new PalletLocation
            {
                PalletNumber = row["PalletNumber"].ToString(),
                LocationID = Convert.ToInt32(row["LocationID"]),
                ScanDateTime = row["ScanDateTime"].ToString()
            };
        }

        private static Recipe PopulateRecipeObj(DataRow row)
        {
            return new Recipe
            {
                RecipeID = Convert.ToInt32(row["RecipeID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                BaseQuantity = Convert.ToInt32(row["BaseQuantity"])
            };
        }

        private static RecipeIngredient PopulateRecipeIngredientObj(DataRow row)
        {
            return new RecipeIngredient
            {
                RecipeIngredientID = Convert.ToInt32(row["RecipeIngredientID"]),
                RecipeID = Convert.ToInt32(row["RecipeID"]),
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                Quantity = Convert.ToDecimal(row["Quantity"]),
                UnitID = Convert.ToInt32(row["UnitID"])
            };
        }
    }
}
