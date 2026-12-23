using Pustok.Data;

namespace Pustok.Services
{
    public class LayoutService(ApplicationDbContext db)
    {
        public Dictionary<string, string> GetSettings()
        {
            return db.Settings.ToDictionary(x => x.Key, x => x.Value);
        }
    }
}
