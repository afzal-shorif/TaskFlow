namespace TaskFlow.Domain.Entities;

public class UserEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; }
	public string Email { get; set; }
	public string Password { get; set; }
	public DateTimeOffset CreatedAt { get; set; }
	public DateTimeOffset? UpdatedAt { get; set; }
	public RoleEntity Role { get; set; }

	public override string ToString()
	{
		return $"{{{Id}, {Name}, {Email}, {Password}, {CreatedAt}, {UpdatedAt}, {Role.ToString()}}}";
	}
}
