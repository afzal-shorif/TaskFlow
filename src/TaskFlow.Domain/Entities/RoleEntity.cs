namespace TaskFlow.Domain.Entities;

public class RoleEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; }

	public override string ToString()
	{
		return $"{{{Id},{Name}}}";
	}
}
