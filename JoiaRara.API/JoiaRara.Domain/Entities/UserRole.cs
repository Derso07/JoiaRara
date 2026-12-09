namespace JoiaRara.Domain.Entities;

public class UserRole : Entity
{

    public UserRole(Guid id, DateTime creatOn, DateTime modifyOn, Guid guid, UserRoleType userRoleType)
    :base (id, creatOn, modifyOn)
    {
        UserRoleType = userRoleType;
    }
    
    public UserRoleType UserRoleType { get; private set; }
    public User User { get; set; }
    public Guid UserId { get; set; }
}