using TravelApi.Models;

namespace TravelApi.Interfaces;

public interface IUserService
{
    IReadOnlyList<User> GetAll();
    User? Get(Guid id);
    
    User Add(UserRequest request);
    User? Update(Guid id, UserRequest request);
    bool Delete(Guid id);
}