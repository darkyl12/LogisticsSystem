using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Repositories
{
    public class ShipmentRepository : IShipmentRepository
    {
        private readonly ApplicationDbContext _Context;
        public ShipmentRepository(ApplicationDbContext context)
        {
            _Context = context;
        }
        public async Task AddAsync(Shipment shipment)
        {
            await _Context.Shipments.AddAsync(shipment);
        }

        public async Task AddTrackingHistoryAsync(TrackingHistory history)
        {
            await _Context.TrackingHistories.AddAsync(history);

        }

        public async Task<List<DeliveryAssignment>> GetAssignmentsByDriverIdAsync(int driverId)
        {
        return await _Context.DeliveryAssignments
       .Include(a => a.Shipment)
       .Where(a => a.DriverId == driverId)
       .OrderByDescending(a => a.AssignedAt)
       .ToListAsync();
        }

        public async Task<Shipment?> GetByIdAsync(int id)
        {
            return await _Context.Shipments.Include(s => s.Customer).Include(s => s.Items).FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Shipment?> GetByTrackingNumberAsync(string trackingNumber)
        {
            return await _Context.Shipments.Include(s => s.Customer).Include(s=>s.Items).FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);
        }

        public async Task<List<TrackingHistory>> GetTrackingHistoriesAsync(int shipmentId)
        {
            return await _Context.TrackingHistories.Where(t => t.ShipmentId == shipmentId).OrderByDescending(t => t.RecordedAt).ToListAsync(); 
                
        }

        public async Task<bool> HasDriverBeenAssignedToShipmentAsync(int shipmentId, int driverId)
        {
            return await _Context.DeliveryAssignments.AnyAsync(a =>
                   a.ShipmentId == shipmentId &&
                   a.DriverId == driverId );
        }

        public async Task<bool> IsShipmentAssignedToDriverAsync(int shipmentId, int driverId)
        {
            return await _Context.DeliveryAssignments.AnyAsync(a =>
                   a.ShipmentId == shipmentId &&
                   a.DriverId == driverId &&
                   a.CompletedAt == null);
        }

        public async Task SaveChangesAsync()
        {
            await _Context.SaveChangesAsync();
        }   
        }
}

