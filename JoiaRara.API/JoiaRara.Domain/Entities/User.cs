using JoiaRara.Domain.Exceptions;

namespace JoiaRara.Domain.Entities;

public class User : Entity
{
    private readonly List<UserRole> _roles = new();
    protected User()
    {
        
    }
    public User(Guid id, DateTime creatOn, DateTime modifyOn,string passwordHash, string name, string cpf, string email, StatusUser statusUser) 
        : base(id, creatOn, modifyOn)
    {
        PasswordHash = passwordHash;
        Name = name;
        Cpf = cpf;
        Email = email;
        StatusUser = statusUser;
    }

    public string PasswordHash { get; private set; }
    public string Name { get; private set; }
    public string Cpf { get; private set; }
    public string Email { get; private set; }
    public StatusUser StatusUser { get; set; }
    public Guid UserRoleId { get; private set; }
    public UserRole UserRole { get; private set; }
    public IReadOnlyCollection<UserRole> Roles => _roles.AsReadOnly();

    public void AddRole(UserRoleType roleType)
    {
        if (_roles.Any(r => r.UserRoleType == roleType))
            throw new DomainException("O usuário já possui esta role.");

        _roles.Add(new UserRole(Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow, Id, roleType));
    }

    public void ModifyStatus(StatusUser statusUser)
    {
        StatusUser = statusUser;
    }
}