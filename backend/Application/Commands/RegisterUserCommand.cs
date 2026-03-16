using Application.Common;
using Application.DTOs;
using Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Commands
{
    public class RegisterUserCommand: IRequest<OperationResult<RegisterUserResponse>>
    {
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Password { get; set; }

        public RegisterUserCommand(string? email, string? phoneNumber, string password)
        {
            Email = email; PhoneNumber = phoneNumber; Password = password;
        }
    }
}
