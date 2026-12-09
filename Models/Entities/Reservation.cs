using Models.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Entities;

public class Reservation
{
    public Reservation(
       int roomId
       , int guestId
       , DateTime dateIn
       , DateTime dateOut,
       decimal totalPrice
       )
    {
        RoomId = roomId;
        GuestId = guestId;
        DateIn = dateIn;
        DateOut = dateOut;
        TotalPrice = totalPrice;
    }
    public int Id { get;  set; }
    public int RoomId { get;  set; }
    public Room Room { get;  set; }
    public int GuestId { get; set; }
    public Guest Guest { get; set; }
    public DateTime DateIn { get; set; }
    public DateTime DateOut { get; set; }
    public decimal TotalPrice {  get; set; }
}
