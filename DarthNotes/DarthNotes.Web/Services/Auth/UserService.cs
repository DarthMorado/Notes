using System.Security.Cryptography;
using System.Text;
using DarthNotes.DB;
using DarthNotes.DB.Entities;
using DarthNotes.DB.Repositories;
// using DarthNotes.Web.DTO;
// using MapsterMapper;

namespace DarthNotes.Web.Services.Auth;

public interface IUserService
{
    public Task<int?> GetUserIdAsync(string email);
    public Task<UserEntity> GetUserAsync(int userId);
    Task<UserEntity?> GetUserByOtpAsync(string otp);
    Task<string?> GenerateAuthToken(int userId);
}

public class UserService : IUserService
{
    private readonly IBaseRepository<UserEntity> _usersRepository;
    private readonly IUnitOfWork _UoW;
    //private readonly IMapper _mapper;
    
    public UserService(IBaseRepository<UserEntity> usersRepository,
        IUnitOfWork uow
        //IMapper mapper
        )
    {
        _usersRepository = usersRepository;
        _UoW = uow;
        //_mapper = mapper;
    }
    
    //todo[vg]:check
    public async Task<int?> GetUserIdAsync(string email)
    {
        var dbUsers = await _usersRepository.FindAsync(x => x.Username == email);
        if (dbUsers.Any())
        {
            if (dbUsers.Count > 1) return null;
            return dbUsers.First().Id;
        }
        else
        {
            //Create new User and return it's Id
            var newUser = new UserEntity()
            {
                Username = email
            };
            await _usersRepository.AddAsync(newUser);
            await _usersRepository.SaveChangesAsync();
            return newUser.Id;
        }
    }

    //todo[vg]:check
    public async Task<UserEntity> GetUserAsync(int userId)
    {
        var user = await _usersRepository.GetByIdAsync(userId);
        //var user = _mapper.Map<UserDto>(entity);
        return user;
    }

    //todo[vg]:check
    public async Task<UserEntity?> GetUserByOtpAsync(string otp)
    {
        var foundUsers = await _usersRepository.FindAsync(x => x.Token == otp);
        if (!foundUsers.Any())
        {
            return null;
        }

        return foundUsers.FirstOrDefault();
        //return _mapper.Map<UserDto>(foundUsers.First());
    }

    // public async Task UpdateUserProfileAsync(int userId)
    // {
    //     var entity = await _usersRepository.GetByIdAsync(userId);
    //
    //     await _usersRepository.UpdateAsync(entity);
    //     await _usersRepository.SaveChangesAsync();
    // }

    //todo[vg]:check
    public async Task<string?> GenerateAuthToken(int userId)
    {
        using (var scope = _UoW.CreateScope())
        {
            var user = await _usersRepository.GetByIdAsync(userId);
            user.Token = Guid.NewGuid().ToString();
            user.TokenDate = DateTime.UtcNow;
            await _usersRepository.UpdateAsync(user);

            scope.Complete();
            return user.Token;
        }
        
    }

    // //todo[vg]:check
    // private string Md5(string input)
    // {
    //     using var md5 = MD5.Create();
    //     byte[] inputBytes = Encoding.UTF8.GetBytes(input);
    //     byte[] hashBytes = md5.ComputeHash(inputBytes);
    //     return Convert.ToHexString(hashBytes).ToLower();
    //
    // }
}