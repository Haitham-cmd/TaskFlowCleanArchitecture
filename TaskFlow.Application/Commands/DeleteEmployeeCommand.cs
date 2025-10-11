using MediatR;
using TaskFlow.Domain.Interfaces;

namespace TaskFlow.Application.Commands
{
    public record DeleteEmployeeCommand(Guid EmployeeId)
        : IRequest<bool>;

    public class DeleteEmployeeCommandHandler(IEmployeeRepository employeeRepository)
        : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            return await employeeRepository.DeleteEmployeeAsync(request.EmployeeId);
        }
    }
}
