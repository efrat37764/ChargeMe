using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task AddAsync(UserPostDto userPostDto);
        Task UpdateAsync(int id, UserUpdateDto userUpdateDto);
        Task<bool> DeleteAsync(int id);
    }
}
