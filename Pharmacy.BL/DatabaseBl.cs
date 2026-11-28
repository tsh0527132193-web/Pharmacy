using Pharmacy.DAL;

namespace Pharmacy.BL
{
    public static class DatabaseBl
    {
        public static void Initialize()
        {
            DbInitializer.Initialize();
        }
    }
}