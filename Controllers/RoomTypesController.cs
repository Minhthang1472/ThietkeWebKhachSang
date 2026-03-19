using HotelManagementApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly HotelDbContext _context;
        private readonly IWebHostEnvironment _env;

        // IWebHostEnvironment giúp chúng ta lấy được đường dẫn vật lý của thư mục project để lưu file
        public RoomTypesController(HotelDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/RoomTypes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomType>>> GetRoomTypes()
        {
            // Trả về danh sách loại phòng KÈM THEO danh sách ảnh của phòng đó (dùng Include)
            return await _context.RoomTypes
                .Include(rt => rt.RoomImages)
                .ToListAsync();
        }

        // POST: api/RoomTypes/{id}/images
        [HttpPost("{id}/images")]
        public async Task<IActionResult> UploadImage(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "Vui lòng chọn một file ảnh." });

            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
                return NotFound(new { Message = "Không tìm thấy loại phòng này." });

            // 1. Tạo thư mục wwwroot/uploads nếu chưa tồn tại
            var webRootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsFolder = Path.Combine(webRootPath, "uploads");
            
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 2. Tạo tên file ngẫu nhiên để không bị trùng (vd: abc-123_anh1.jpg)
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 3. Copy file người dùng gửi lên vào thư mục vật lý
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // 4. Lưu thông tin (đường dẫn ảnh) vào Database
            var roomImage = new RoomImage
            {
                RoomTypeId = id,
                ImageUrl = "/uploads/" + uniqueFileName,
                IsPrimary = false // Mặc định ảnh mới up không phải là ảnh bìa chính
            };

            _context.RoomImages.Add(roomImage);
            await _context.SaveChangesAsync();

            return Ok(new { 
                Message = "Upload ảnh thành công!", 
                ImageUrl = roomImage.ImageUrl 
            });
        }
    }
}