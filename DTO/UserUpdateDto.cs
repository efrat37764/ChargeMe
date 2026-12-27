using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace DTO
{
    public class UserUpdateDto
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}