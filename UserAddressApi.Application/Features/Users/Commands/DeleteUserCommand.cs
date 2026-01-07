using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using UserAddressApi.Domain.Interfaces;

namespace UserAddressApi.Application.Features.Users.Commands
{
    public class DeleteUserCommand : IRequest
    {
        public Guid Id { get; }

        public DeleteUserCommand(Guid id)
        {
            Id = id;
        }
    }

    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var userExists = await _userRepository.ExistsAsync(request.Id);
            if (!userExists)
                throw new ArgumentException($"El usuario con ID {request.Id} no existe");

            await _userRepository.DeleteAsync(request.Id);
        }
    }
}