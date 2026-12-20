namespace Webshop.Api.Entities;

public enum UserRole
{
	Customer = 0,
	Admin = 1
}

public enum OrderStatus
{
	Pending = 0,
	Processing = 1,
	Shipped = 2,
	Delivered = 3,
	Canceled = 4
}

public enum ReservationStatus
{
	Active = 0,
	Completed = 1,
	Released = 2
}