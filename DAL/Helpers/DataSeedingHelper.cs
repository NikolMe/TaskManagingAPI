using Domain.Models;

namespace DAL.Helpers;

public static class DataSeedingHelper
{
    public static object[] GetUsers()
    {
        return
        [
            new User
            {
                Name = "Test User 1",
            },
            new User
            {
                Name = "Test User 2",
            },
            new User
            {
                Name = "Test User 3",
            },
        ];
    }
}