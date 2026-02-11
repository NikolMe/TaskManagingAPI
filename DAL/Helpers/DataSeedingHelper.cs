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
                Id = Guid.Parse("7e2b1c7a-2e2a-4c7e-9b6a-8e3f2a1b4c5d"),
                Name = "Test User 1",
            },
            new User
            {
                Id = Guid.Parse("3f8d9e1b-6c4a-4b2e-8d7f-1a2b3c4d5e6f"),
                Name = "Test User 2",
            },
            new User
            {
                Id = Guid.Parse("9a1b2c3d-4e5f-6a7b-8c9d-0e1f2a3b4c5d"),
                Name = "Test User 3",
            },
        ];
    }
}