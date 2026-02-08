using ASP_DZ_4.Interface;

namespace ASP_DZ_4.Repositories
{
    public static class RepositoriesExtensions
    {
        public static void AddUserServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<IUserRepository,UserRepository>();
        }
    }
}
