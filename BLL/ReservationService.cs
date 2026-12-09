using DAL;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.DTOs;
using Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL;

public class ReservationService
{

    public async Task<OperationResult<List<Reservation>>> GetAllReservationsAsync()
    {
        using var db=DbConnectionFactory.Create();
        var reservs = await db.Reservations
            .Include(r=>r.Guest)
            .Include(r=>r.Room)
            .ToListAsync();
        return OperationResult<List<Reservation>>.Ok(reservs);
    }
    public async Task<OperationResult<Reservation>> GetReservationByIdAsync(int id)
    {
        if(id <= 0)
        {
            return OperationResult<Reservation>.Failed("شناسه وارد شده نامعتبر است");
        }
        using var db=DbConnectionFactory.Create();
        var reserv = await db.Reservations
            .Include(r => r.Guest)
            .Include(r => r.Room)
            .SingleOrDefaultAsync(r => r.Id == id);
        if (reserv == null)
        {
            return OperationResult<Reservation>.Failed("رزروی با این شناسه موجود نمی باشد");
        }
        return OperationResult<Reservation>.Ok(reserv);
            
    }
    public async Task<OperationResult> AddReservationAsync(ReservationDto reservationDto)
    {
        var result=await ValidateReservationAsync(reservationDto);
        if(!result.Success)
        {
            return result;
        }
        using var db=DbConnectionFactory.Create();
        var exist = await db.Reservations
            .AnyAsync(
             r=>r.RoomId== reservationDto.RoomId
             && r.DateIn<reservationDto.DateOut
             && r.DateOut>reservationDto.DateIn
             );
        if(exist)
        {
            return OperationResult.Failed("این اتاق دارای رزرو هست");
        }
        var totalPriceResult=await GetTotalPrice(reservationDto.RoomId, reservationDto.DateIn,reservationDto.DateOut);
        if(!totalPriceResult.Success)
        {
            return totalPriceResult;
        }
        var reserv=new Reservation
            (
            reservationDto.RoomId,
            reservationDto.GuestId,
            reservationDto.DateIn,
            reservationDto.DateOut,
            totalPriceResult.Data
            );
        
        db.Reservations.Add(reserv);
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult> RemoveReservationAsync(int id)
    {
        using var db = DbConnectionFactory.Create();
        var reserv= await db.Reservations.SingleOrDefaultAsync(r=>r.Id==id);
        if( reserv==null )
        {
            return OperationResult.Failed("رزروی با این شناسه موجود نمی باشد");
        }
        db.Reservations.Remove( reserv );
        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }
    public async Task<OperationResult> UpdateReservationAsync(ReservationDto reservationDto)
    {
        var result = await ValidateReservationAsync(reservationDto);
        if (!result.Success)
        {
            return result;
        }
        using var db = DbConnectionFactory.Create();
        var oldReserv = await db.Reservations.SingleOrDefaultAsync(r => r.Id == reservationDto.Id);
        if (oldReserv == null)
        {
            return OperationResult.Failed("رزروی با این شناسه موجود نمی باشد");
        }
        var exist = await db.Reservations
            .AnyAsync(
             r => r.Id != reservationDto.Id
             && r.RoomId == reservationDto.RoomId
             && r.DateIn < reservationDto.DateOut
             && r.DateOut > reservationDto.DateIn
             );
        if (exist)
        {
            return OperationResult.Failed("این اتاق دارای رزرو هست");
        }
        var totalPriceResult=await GetTotalPrice(reservationDto.RoomId, reservationDto.DateIn,reservationDto.DateOut);
        if (!totalPriceResult.Success)
        {
            return totalPriceResult;
        }
        oldReserv.RoomId= reservationDto.RoomId;
        oldReserv.GuestId= reservationDto.GuestId;
        oldReserv.DateIn = reservationDto.DateIn;
        oldReserv.DateOut = reservationDto.DateOut;
        oldReserv.TotalPrice = totalPriceResult.Data;

        await db.SaveChangesAsync();
        return OperationResult.Ok();
    }

    public async Task<OperationResult<int>> GetReservationCountAsync()
    {
        using var db=DbConnectionFactory.Create();
        var count=await db.Reservations
            .Where(r=>r.DateIn>=DateTime.Today)
            .CountAsync();
        return OperationResult<int>.Ok(count);
    }
    public async Task<OperationResult<List<Reservation>>> GetUpComingReservationAsync(int take = 5)
    {
            using var db = DbConnectionFactory.Create();
            var reserv = await db.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .Where(r=>r.DateIn >= DateTime.Today)
                .OrderBy(r=>r.DateIn)
                .Take(take)
                .ToListAsync();
            return OperationResult<List<Reservation>>.Ok(reserv);
    }
    public async Task<OperationResult<decimal>> GetTotalPrice(int roomId,DateTime dateIn,DateTime dateOut)
    {
        if (roomId <= 0 || dateIn.Date >= dateOut.Date)
        {
            return OperationResult<decimal>.Failed("اطلاعات محاسبات نا معتبر است");
        }
        using var db=DbConnectionFactory.Create();
        var room=await db.Rooms.FindAsync(roomId);
        if (room == null)
        {
            return OperationResult<decimal>.Failed("اتاقی با این شناسه موجود نمی باشد");
        }
        var nights = (dateOut.Date - dateIn.Date).Days;
        var totalPrice = nights * room.Price;
        return OperationResult<decimal>.Ok(totalPrice);
    }
    public async Task<OperationResult<decimal>> GetMonthlyReservAsync()
    {
        var startOfMonth=new DateTime(DateTime.Today.Year,DateTime.Today.Month,1);
        var endOfMonth=startOfMonth.AddMonths(1).AddDays(-1);
        using var db=DbConnectionFactory.Create();
        var monthly=await db.Reservations
            .Where(r=>r.DateIn<endOfMonth&& r.DateOut>startOfMonth)
            .SumAsync(r=>r.TotalPrice);
        return OperationResult<decimal>.Ok(monthly);
    }
    private async Task<OperationResult> ValidateReservationAsync(ReservationDto reservationDto)
    {
        using var db = DbConnectionFactory.Create();
        if (reservationDto == null)
        {
            return OperationResult.Failed("داده های رزرو خالی است");
        }
        var roomExist = await db.Rooms.AnyAsync(r => r.Id == reservationDto.RoomId);
        if (reservationDto.RoomId <= 0 || !roomExist)
        {
            return OperationResult.Failed("شناسه اتاق نا معتبر است");
        }
        var guestExist = await db.Guests.AnyAsync(r => r.Id == reservationDto.GuestId);
        if (reservationDto.GuestId <= 0 || !guestExist)
        {
            return OperationResult.Failed("شناسه مهمان نامعتبر است");
        }
        if (reservationDto.DateIn >= reservationDto.DateOut || reservationDto.DateIn < DateTime.Today)
        {
            return OperationResult.Failed("تاریخ رزرو نا معتبر است");
        }
        return OperationResult.Ok();
    }
}
