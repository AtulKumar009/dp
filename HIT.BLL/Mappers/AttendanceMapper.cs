using HIT.Common.DTOs.Attendance;
using HIT.Common.DTOs.Location;
using HIT.DAL.Models.Attendance;
using HIT.DAL.Models.Location;
using System;

namespace HIT.BLL.Mappers
{
    public static class AttendanceMapper
    {
        public static EmployeeAttendance ToEmployeeAttendance(this CreateAttendanceRequest dto)
        {
            return new EmployeeAttendance
            {
                EmployeeId = dto.EmployeeId,
                AttendanceDate = dto.AttendanceDate,
                InTime = dto.InTime,
                OutTime = dto.OutTime,
                Status = dto.Status,
                WorkType = dto.WorkType,
                ShiftId = dto.ShiftId,
                PunchType = dto.PunchTypeCode,

                // ✅ Add biometric fields
                DeviceId = dto.DeviceId,
                VerificationMode = dto.VerificationMode,
                IsManual = dto.IsManual ?? false  // Default to false if null
            };
        }

        public static EmployeeAttendance ToEmployeeAttendance(this UpdateAttendanceRequest dto)
        {
            return new EmployeeAttendance
            {
                AttendanceId = dto.AttendanceId,
                EmployeeId = dto.EmployeeId,
                AttendanceDate = dto.AttendanceDate,
                InTime = dto.InTime,
                OutTime = dto.OutTime,
                Status = dto.Status,
                WorkType = dto.WorkType,
                ShiftId = dto.ShiftId,
                PunchType = dto.PunchTypeCode,

                // ✅ Add biometric fields (if UpdateAttendanceRequest has them)
                DeviceId = dto.DeviceId,
                VerificationMode = dto.VerificationMode,
                IsManual = dto.IsManual ?? false
            };
        }

        public static AttendanceResponse ToAttendanceResponse(this EmployeeAttendance model, LocationModel? location = null)
        {
            return new AttendanceResponse
            {
                AttendanceId = model.AttendanceId,
                EmployeeId = model.EmployeeId,
                AttendanceDate = model.AttendanceDate,
                InTime = model.InTime,
                OutTime = model.OutTime,
                TotalHours = model.TotalHours,
                Status = model.Status,
                WorkType = model.WorkType,
                ShiftId = model.ShiftId,
                Latitude = location?.Latitude ?? model.Latitude,
                Longitude = location?.Longitude ?? model.Longitude,
                AccuracyMeters = location?.AccuracyMeters,
                Source = location?.Source,
                Address = location?.Address,
                City = location?.City,
                State = location?.State,
                Country = location?.Country,
                PostalCode = location?.PostalCode,
                LocationType = location?.LocationType,
                DeviceInfo = location?.DeviceInfo,
                IPAddress = location?.IPAddress,
                CapturedAt = location?.CapturedAt,
                CreatedAt = model.CreatedAt,
                PunchType = model.PunchType,

                // ✅ Add biometric fields
                DeviceId = model.DeviceId,
                VerificationMode = model.VerificationMode,
                IsManual = model.IsManual
            };
        }

        public static LocationModel? ToLocationModel(this LocationModelResponse response)
        {
            if (response == null) return null;

            return new LocationModel
            {
                LocationId = response.LocationId,
                UserId = response.UserId,
                UserName = response.UserName,
                Latitude = response.Latitude,
                Longitude = response.Longitude,
                AccuracyMeters = response.AccuracyMeters,
                Source = response.Source,
                Address = response.Address,
                City = response.City,
                State = response.State,
                Country = response.Country,
                PostalCode = response.PostalCode,
                LocationType = response.LocationType,
                DeviceInfo = response.DeviceInfo,
                IPAddress = response.IPAddress,
                CapturedAt = response.CapturedAt,
                CompanyId = response.CompanyId,
                CreatedAt = response.CreatedAt
            };
        }
    }
}
