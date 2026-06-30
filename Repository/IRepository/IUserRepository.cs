using System;
using ApiEcommerce.Models;
using ApiEcommerce.Models.Dtos;

namespace ApiEcommerce.Repository.IRepository;


public interface IUserRepository
{
    ICollection<ApplicationUser> GetUsers();

    ApplicationUser? GetUser(string id);

    bool IsUniqueUser(string Name);
    Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto);
    Task<UserDataDto> Register(CreateUserDto createUserDto);
}


//
//    - Login
//        → Recibe un objeto UserLoginDto y devuelve un UserLoginResponseDto de forma asíncrona (Task).
//
//    - Register
//        → Recibe un objeto CreateUserDto y devuelve un objeto User de forma asíncrona (Task).




