using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Infrastructure.Repositories
{
    public class DeliveryAssignmentRepository : IDeliveryAssignmentRepository
    {
        private readonly ApplicationDbContext _context;
        public DeliveryAssignmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(DeliveryAssignment deliveryAssignment)
        {
            await _context.DeliveryAssignments.AddAsync(deliveryAssignment);
        }

        public async Task<DeliveryAssignment?> GetActiveByDriverIdAsync(int driverId)
        {
            return await _context.DeliveryAssignments.FirstOrDefaultAsync(da => da.DriverId == driverId && da.CompletedAt == null);
        }

        public async Task<DeliveryAssignment?> GetActiveByShipmentIdAsync(int shipmentId)
        {
            return await _context.DeliveryAssignments.FirstOrDefaultAsync(da => da.ShipmentId == shipmentId && da.CompletedAt == null );
        }

        public async Task<DeliveryAssignment?> GetActiveByVehicleIdAsync(int vehicleId)
        {
            return await _context.DeliveryAssignments.FirstOrDefaultAsync(da => da.VehicleId == vehicleId && da.CompletedAt == null);
        }

        public async Task<DeliveryAssignment?> GetByIdAsync(int id)
        {
            return await _context.DeliveryAssignments.FirstOrDefaultAsync(da => da.Id == id); 
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
