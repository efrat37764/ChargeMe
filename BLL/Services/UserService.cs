using AutoMapper;
using DAL.Data;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IImageService _imageService;

        public UserService(IUserRepository userRepository, IMapper mapper, IImageService imageService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _imageService = imageService;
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
            string? imageFileName = null;

            if (userPostDto.ImageFile != null)
            {
                imageFileName = await _imageService.SaveAsync(userPostDto.ImageFile);
                user.Image = imageFileName;
            }

            try
            {
                await _userRepository.AddAsync(user);
            }
            catch
            {
                if (imageFileName != null)
                    _imageService.Delete(imageFileName);

                throw;
            }
        }

        public async Task UpdateAsync(int id, UserUpdateDto userUpdateDto)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return;

            var oldImageFileName = user.Image;
            _mapper.Map(userUpdateDto, user);

            string? newImageFileName = null;
            if (userUpdateDto.ImageFile != null)
            {
                newImageFileName = await _imageService.SaveAsync(userUpdateDto.ImageFile);
                user.Image = newImageFileName;
            }

            try
            {
                await _userRepository.UpdateAsync(user);
            }
            catch
            {
                if (newImageFileName != null)
                    _imageService.Delete(newImageFileName);

                throw;
            }

            if (newImageFileName != null && oldImageFileName != null)
                _imageService.Delete(oldImageFileName);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return false;

            var deleted = await _userRepository.DeleteAsync(id);
            if (deleted && user.Image != null)
                _imageService.Delete(user.Image);

            return deleted;
        }
    }
}
