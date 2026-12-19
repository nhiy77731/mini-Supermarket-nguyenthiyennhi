using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    public class CustomersController(SupermarketDbContext context) : ControllerBase
    {
        private readonly SupermarketDbContext _context = context;

        // Hàm nghiệp vụ nội bộ: Tự động tính hạng thẻ dựa trên điểm tích lũy
        private string CalculateRank(int points)
        {
            if (points >= 1000) return "Kim cương";
                if (points >= 500) return "Vàng";
                if (points >= 100) return "Bạc";
                return "Chuẩn";
        }

        // 1. READ: Lấy toàn bộ danh sách khách hàng (GET /api/customers)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers.AsNoTracking().ToListAsync();
            return Ok(customers);
        }

        // 2. READ: Lấy chi tiết khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại!" });
            }

            var result = await _context.Customers
                .AsNoTracking()
                .Where(customer => customer.CustomerName.Contains(keyword)
                    || customer.PhoneNumber.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng (POST /api/customers)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và Số điện thoại không được để trống!" });
            }

            var phoneNumber = newCustomer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(customer => customer.PhoneNumber == phoneNumber))
            {
                return BadRequest(new { message = "Số điện thoại này đã được đăng ký!" });
            }

            newCustomer.CustomerId = 0;
            newCustomer.PhoneNumber = phoneNumber;
            newCustomer.MembershipRank = CalculateRank(newCustomer.RewardPoints);
            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin & điểm tích lũy khách hàng (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            var phoneNumber = updateCustomer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(existingCustomer =>
                existingCustomer.PhoneNumber == phoneNumber && existingCustomer.CustomerId != id))
            {
                return BadRequest(new { message = "Số điện thoại đã thuộc về khách hàng khác!" });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = phoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = CalculateRank(updateCustomer.RewardPoints);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng theo ID (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}