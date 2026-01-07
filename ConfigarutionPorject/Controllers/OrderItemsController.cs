using AutoMapper;
using ConfigarutionPorject.DAL.EFCORE;
using ConfigarutionPorject.Entities.DTOs.OrderDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConfigarutionPorject.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly AppBackendContext _context;
        IMapper _mapper;

        public OrderItemsController(AppBackendContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]

        public async Task<ActionResult> GetOrderItems()
        {
            var orderitems = await _context.Orders.ToListAsync();
            var maporderitems = _mapper.Map<List<GetOrderDto>>(orderitems);
            return Ok(maporderitems);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrderItem(CreateOrderDto dto)
        {
            var orderitem = _mapper.Map<Entities.OrderItem>(dto);
            _context.OrderItems.Add(orderitem);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut]

        public async Task<IActionResult> UpdateOrderItem(Guid id, UpdateOrderDto dto)
        {
            var orderitem = await _context.OrderItems.FirstOrDefaultAsync(c => c.Id==id);
            if (orderitem == null)
            {
                return NotFound();
            }
            _mapper.Map(dto, orderitem);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete]

        public async Task<IActionResult> DeleteOrderItem(Guid id)
        {
            var orderitem = await _context.OrderItems.FirstOrDefaultAsync(c => c.Id == id);
            if (orderitem == null)
            {
                return NotFound();
            }
            _context.OrderItems.Remove(orderitem);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet]

        public async Task<ActionResult<GetOrderDto>> GetOrderItemId(Guid id)
        {
            var orderitem = await _context.OrderItems.FirstOrDefaultAsync(c => c.Id == id);
            if (orderitem == null)
            {
                return NotFound();
            }
            var maporderitem = _mapper.Map<GetOrderDto>(orderitem);
            return Ok(maporderitem);
        }

    }
}
