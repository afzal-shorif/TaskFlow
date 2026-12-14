using TaskFlow.Model;

namespace TaskFlow.Application.Service;

public interface ICurrentUserService
{
	public UserDto User { get; set; }
}
