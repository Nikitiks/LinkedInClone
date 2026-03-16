using Application.Commands;
using Application.Common;
using Application.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;

namespace Application.Handlers
{
    internal class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, OperationResult<RegisterUserResponse>>
    {
        private readonly UserManager<User> _userManager;
        
        public RegisterUserCommandHandler(UserManager<User> userManager)
        {
            _userManager = userManager;
        }
        public async Task<OperationResult<RegisterUserResponse>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User();

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                user.UserName = request.Email;
                user.Email = request.Email;
            }
            else if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                user.PhoneNumber = request.PhoneNumber;
                user.UserName = request.PhoneNumber;
            }

            var res = await _userManager.CreateAsync(user, request.Password);

            if (!res.Succeeded)
            {
                return new OperationResult<RegisterUserResponse> { Errors = res.Errors.Select(e=>e.Description).ToList(), IsSuccess = false };
            }

            return new OperationResult<RegisterUserResponse> { Data = new RegisterUserResponse { UserId = user.Id }, IsSuccess = true };
        }
    }
}
