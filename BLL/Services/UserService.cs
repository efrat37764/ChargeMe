using AutoMapper;
using DAL.Data;
using DAL.Repositories;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return null;

            return _mapper.Map<UserDto>(user);
        }

        public async Task AddAsync(UserPostDto userPostDto)
        {
            var user = _mapper.Map<User>(userPostDto);
            await _userRepository.AddAsync(user);
        }

        public async Task UpdateAsync(UserUpdateDto userUpdateDto)
        {
            var existing = await _userRepository.GetByIdAsync(userUpdateDto.Id);

            if (existing == null)
                throw new KeyNotFoundException($"User {userUpdateDto.Id} not found");

            _mapper.Map(userUpdateDto, existing);
            await _userRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }
    }
}
