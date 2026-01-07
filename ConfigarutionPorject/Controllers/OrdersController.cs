using AutoMapper;
using ConfigarutionPorject.DAL.EFCORE;
using ConfigarutionPorject.Entities;
using ConfigarutionPorject.Entities.DTOs.CagtegoryDtos;
using ConfigarutionPorject.Entities.DTOs.OrderDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConfigarutionPorject.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppBackendContext _context;
        IMapper   _mapper;

        public OrdersController(AppBackendContext context,
     IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]

        public async Task  <ActionResult> GetOrders()
        {
            var orders = await _context.Orders.ToListAsync();
            var maporders = _mapper.Map<List<GetOrderDto>>(orders);
            return Ok(maporders);
        }

        [HttpPost]

        public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
        {
            var order = _mapper.Map<Order>(dto);
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut]

        public async Task<IActionResult> UpdateOrder(Guid id, UpdateOrderDto dto)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(c => c.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            _mapper.Map(dto, order);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<GetOrderDto>> GetOrderId(Guid id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(c => c.Id== id);
            if (order == null)
            {
                return NotFound();
            }
            var maporder = _mapper.Map<GetOrderDto>(order);
            return Ok(maporder);
        }

        [HttpDelete]

        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(c => c.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
