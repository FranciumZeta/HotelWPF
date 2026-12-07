using HotelWPF.Data;
using System.Configuration;
using System.Data;
using System.Windows;

namespace HotelWPF
{
  
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            using var db = new HotelDbContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }
    }

}
