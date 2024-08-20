using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class DataService
    {
        private readonly DataRepo repo;

        public DataService()
        {
            repo = new DataRepo();
        }

        public List<Recipe> GetRecipes()
        {
            return repo.GetRecipes();
        }

        public List<RecipeIngredient> GetRecipeIngredients()
        {
            return repo.GetRecipeIngredients();
        }

        public List<Pallet> GetPallets()
        {
            return repo.GetPallets();
        }

        public List<PalletLocation> GetPalletLocations()
        {
            return repo.GetPalletLocations();
        }

        public bool InsertConsumption(Consumption info)
        {
            return repo.InsertConsumption(info);
        }

        public bool InsertPalletLocation(PalletLocation info)
        {
            return repo.InsertPalletLocation(info);
        }

        public bool InsertBatchTracking(BatchTracking info)
        {
            if (DateTime.TryParseExact(info.StartDateTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime start))
                return repo.InsertBatchTracking(info, start);
            return false;
        }
    }
}
