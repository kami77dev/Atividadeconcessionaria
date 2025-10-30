using Concessionaria.Application.DTOs;
using Concessionaria.Application.Interfaces;
using Concessionaria.Infrastructure.Repositories;
using Concessionaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Concessionaria.Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly Concessionaria.Infrastructure.Data.ConcessionariaDbContext _context;


        public VehicleService(IVehicleRepository vehicleRepository, Concessionaria.Infrastructure.Data.ConcessionariaDbContext context)
        {
            _vehicleRepository = vehicleRepository;
            _context = context;
        }


        public async Task<IEnumerable<VehicleDto>> GetAllAsync()
        {
            var vehicles = await _vehicleRepository.GetAllWithBrandAsync();
            return vehicles.Select(v => new VehicleDto
            {
                Id = v.Id,
                BrandId = v.BrandId,
                BrandName = v.Brand?.Name ?? "",
                Model = v.Model,
                Year = v.Year,
                Price = v.Price
            });
        }
        public async Task<VehicleDto> CreateAsync(CreateVehicleViewModel vm)
        {
            var entity = new Vehicle
            {
                Model = vm.Model,
                Year = vm.Year,
                Price = vm.Price,
                BrandId = vm.BrandId
            };
            await _vehicleRepository.AddAsync(entity);
            await _context.SaveChangesAsync();


            return new VehicleDto
            {
                Id = entity.Id,
                Model = entity.Model,
                Year = entity.Year,
                Price = entity.Price,
                BrandId = entity.BrandId
            };
        }


        public async Task<bool> UpdateAsync(int id, CreateVehicleViewModel vm)
        {
            var existing = await _vehicleRepository.GetByIdAsync(id);
            if (existing == null) return false;
            existing.Model = vm.Model;
            existing.Year = vm.Year;
            existing.Price = vm.Price;
            existing.BrandId = vm.BrandId;
            _vehicleRepository.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _vehicleRepository.GetByIdAsync(id);
            if (existing == null) return false;
            _vehicleRepository.Delete(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}