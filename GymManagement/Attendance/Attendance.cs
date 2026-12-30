
using System;

namespace GymManagement
{
    public class Attendance
    {
        private string attendanceId = "";
        private string memberId = "";
        private string attendanceDate = "";
        private string checkInTime = "";
        private string checkOutTime = "";
        private string status = "";
        private static int nextId = 1;

        public Attendance(string member, string date, string checkIn, string attendanceStatus)
        {
            attendanceId = "A" + nextId.ToString("D3");
            nextId++;
            SetMemberID(member);
            SetDate(date);
            SetCheckInTime(checkIn);
            SetStatus(attendanceStatus);
        }

        public string GetAttendanceID()
        {
            return attendanceId;
        }

        public string GetMemberID()
        {
            return memberId;
        }

        public void SetMemberID(string id)
        {
            if (id != "")
            {
                memberId = id;
            }
        }

        public string GetDate()
        {
            return attendanceDate;
        }

        public void SetDate(string date)
        {
            if (date != "")
            {
                attendanceDate = date;
            }
        }

        public string GetCheckInTime()
        {
            return checkInTime;
        }

        public void SetCheckInTime(string time)
        {
            if (time != "")
            {
                checkInTime = time;
            }
        }

        public string GetCheckOutTime()
        {
            return checkOutTime;
        }

        public void SetCheckOutTime(string time)
        {
            if (time != "")
            {
                checkOutTime = time;
            }
        }

        public string GetStatus()
        {
            return status;
        }

        public void SetStatus(string attendanceStatus)
        {
            if (attendanceStatus == "Present" || attendanceStatus == "Late" || attendanceStatus == "Absent")
            {
                status = attendanceStatus;
            }
        }

        public void ShowAttendance()
        {
            Console.WriteLine("Attendance ID: " + attendanceId);
            Console.WriteLine("Member ID: " + memberId);
            Console.WriteLine("Date: " + attendanceDate);
            Console.WriteLine("Check In: " + checkInTime);
            Console.WriteLine("Check Out: " + checkOutTime);
            Console.WriteLine("Status: " + status);
        }
    }
}
