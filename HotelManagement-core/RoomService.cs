using Models;
using DAL;
using System;
using System.Collections.Generic;
using System.Text;
using Models.Entities;
using Microsoft.EntityFrameworkCore;
using Models.DTOs;

namespace HotelManagement_core
{
    public class RoomService
    {
        public async Task<OperationResult<List<Room>>> GetAllRoomsAsync()
        {
            using var db=DbConnectionFactory.Create();
            var rooms=await db.Rooms.ToListAsync();
            return OperationResult<List<Room>>.Ok(rooms);
        }
        public async Task<OperationResult> AddRoomAsync(RoomDto roomDto)
        {
            var result = Validation(roomDto);
            if (!result.Success)
            {
                return result;
            }
            using var db = DbConnectionFactory.Create();
            var exist=await db.Rooms.AnyAsync(r=>r.RoomNumber == roomDto.RoomNumber);
            if (exist)
            {
                return OperationResult.Failed("شماره اتاق وارد شده تکراری می باشد");
            }
            var room = new Room(roomDto.RoomNumber, roomDto.Capacity, roomDto.Price);
            db.Rooms.Add(room);
            await db.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<OperationResult> RemoveRoomAsync(int id)
        {
            if (id < 0)
            {
                return OperationResult.Failed("ایدی وارد شده معتبر نمی باشد");
            }
            using var db= DbConnectionFactory.Create();
            var exist=await db.Rooms.AnyAsync(r=>r.Id == id);
            if (!exist)
            {
                return OperationResult.Failed("ایدی وارد شده موجود نمی باشد ");
            }
            exist= await db.Reservations.AnyAsync(r=>r.RoomId==id);
            if (exist)
            {
                return OperationResult.Failed("این اتاق دارای رزرو است");
            }
            var a_room=await db.Rooms.SingleOrDefaultAsync(r=>r.Id==id);
            if(a_room==null)
            {
                return OperationResult.Failed("اتاقی موجود نمی باشد");
            }
            var room = new Room(a_room.RoomNumber, a_room.Capacity, a_room.Price);
            db.Rooms.Remove(room);
            await db.SaveChangesAsync() ;
            return OperationResult.Ok();
        }

        public async Task<OperationResult<Room>> GetRoomAsync(int id)
        {
            if (id < 0)
            {
                return OperationResult<Room>.Failed("ایدی وارد شده معتبر نمی باشد");
            }
            using var db= DbConnectionFactory.Create();
            var room= await db.Rooms.SingleOrDefaultAsync(r=>r.Id==id);
            if (room == null)
            {
                return OperationResult<Room>.Failed("ایدی وارد شده معتبر نمی باشد");
            }
            return OperationResult<Room>.Ok(room);
        }

        public async Task<OperationResult> UpdateRoomAsync(RoomDto roomDto)
        {
            var result = Validation(roomDto);
            if (!result.Success)
            {
                return result;
            }
            using var db=DbConnectionFactory.Create();
            var oldRoom=await db.Rooms.SingleAsync(r=>r.Id == roomDto.Id);
            var exist=await db.Rooms.AnyAsync(r=>r.RoomNumber==roomDto.RoomNumber);
            if(exist)
            {
                return OperationResult.Failed("شماره اتاق تکراری می باشد");
            }
            oldRoom.RoomNumber = roomDto.RoomNumber;
            oldRoom.Capacity = roomDto.Capacity;
            oldRoom.Price = roomDto.Price;
            await db.SaveChangesAsync();
            return OperationResult.Ok();
        }
        private OperationResult Validation(RoomDto room)
        {
            if (room == null)
            {
                return OperationResult.Failed("لطفا اطلاعات را وارد کنید");
            }
            if (room.RoomNumber < 100 || room.RoomNumber>120)
            {
                return OperationResult.Failed("شماره اتاق باید بین 100 تا 120 باشد");
            }
            if(room.Capacity<=0 || room.Capacity>5)
            {
                return OperationResult.Failed("ظرفیت وارد شده معتبر نمی باشد");
            }
            if(room.Price<=0)
            {
                return OperationResult.Failed("مبلغ نامعتبر است");
            }
            return OperationResult.Ok();
        }
    }
}
