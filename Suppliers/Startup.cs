using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Suppliers.Startup))]
namespace Suppliers
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
