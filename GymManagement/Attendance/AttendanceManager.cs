using System;

namespace GymManagement
{
    public class AttendanceManager
    {
        private Attendance[] records = new Attendance[100];
        private int attendanceCount = 0;

        private int SearchAttendance(string attendanceId)
        {
            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetAttendanceID() == attendanceId)
                {
                    return i;
                }
            }

            return -1;
        }

        public void MarkCheckIn(MemberManager memberManager)
        {
            if (attendanceCount >= records.Length)
            {
                Console.WriteLine("Attendance records are full.");
                return;
            }

            Console.Write("Enter Member ID: ");
            string memberId = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter Date: ");
            string date = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter Check In Time: ");
            string checkIn = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter Status (Present/Late/Absent): ");
            string status = Convert.ToString(Console.ReadLine()) ?? "";

            if (memberId == "" || date == "" || checkIn == "")
            {
                Console.WriteLine("All fields are required.");
                return;
            }

            if (status != "Present" && status != "Late" && status != "Absent")
            {
                Console.WriteLine("Invalid attendance status.");
                return;
            }

            if (memberManager.MemberExists(memberId) == false)
            {
                Console.WriteLine("Member not found.");
                return;
            }

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetMemberID() == memberId &&
                    records[i].GetDate() == date)
                {
                    Console.WriteLine("Attendance already marked for this member on this date.");
                    return;
                }
            }

            Attendance newRecord = new Attendance(memberId, date, checkIn, status);
            records[attendanceCount] = newRecord;
            attendanceCount++;

            Console.WriteLine("Attendance marked successfully.");
            Console.WriteLine("Attendance ID: " + newRecord.GetAttendanceID());
        }

        public void MarkCheckOut()
        {
            Console.Write("Enter Attendance ID: ");
            string attendanceId = Convert.ToString(Console.ReadLine()) ?? "";

            int index = SearchAttendance(attendanceId);

            if (index == -1)
            {
                Console.WriteLine("Attendance record not found.");
                return;
            }

            if (records[index].GetStatus() == "Absent")
            {
                Console.WriteLine("Absent member cannot check out.");
                return;
            }

            if (records[index].GetCheckOutTime() != "")
            {
                Console.WriteLine("Check out is already marked for this record.");
                return;
            }

            Console.Write("Enter Check Out Time: ");
            string checkOut = Convert.ToString(Console.ReadLine()) ?? "";

            if (checkOut == "")
            {
                Console.WriteLine("Check out time is required.");
                return;
            }

            records[index].SetCheckOutTime(checkOut);
            Console.WriteLine("Check out marked successfully.");
        }

        public void ViewByMember(string memberId)
        {
            bool found = false;

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetMemberID() == memberId)
                {
                    records[i].ShowAttendance();
                    Console.WriteLine("--------------------");
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No attendance found for this member.");
            }
        }

        public void ViewByMember(string memberId, string date)
        {
            bool found = false;

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetMemberID() == memberId &&
                    records[i].GetDate() == date)
                {
                    records[i].ShowAttendance();
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No attendance found.");
            }
        }

        public void ViewByDate(string date)
        {
            bool found = false;

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetDate() == date)
                {
                    records[i].ShowAttendance();
                    Console.WriteLine("--------------------");
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No attendance found for this date.");
            }
        }

        public void CalculateAttendancePercentage(string memberId)
        {
            int totalDays = 0;
            int presentDays = 0;

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetMemberID() == memberId)
                {
                    totalDays++;

                    if (records[i].GetStatus() == "Present" ||
                        records[i].GetStatus() == "Late")
                    {
                        presentDays++;
                    }
                }
            }

            if (totalDays == 0)
            {
                Console.WriteLine("No attendance records found.");
                return;
            }

            double percentage = (double)presentDays / totalDays * 100;

            Console.WriteLine("Member ID: " + memberId);
            Console.WriteLine("Total Days: " + totalDays);
            Console.WriteLine("Present Days: " + presentDays);
            Console.WriteLine("Attendance Percentage: " + percentage + "%");
        }

        public void ViewAbsentList()
        {
            bool found = false;

            Console.WriteLine("ABSENT MEMBERS LIST");

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetStatus() == "Absent")
                {
                    Console.WriteLine("Member ID: " + records[i].GetMemberID());
                    Console.WriteLine("Date: " + records[i].GetDate());
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No absent members found.");
            }
        }

        public void ViewAllAttendance()
        {
            if (attendanceCount == 0)
            {
                Console.WriteLine("No attendance records available.");
                return;
            }

            for (int i = 0; i < attendanceCount; i++)
            {
                records[i].ShowAttendance();
                Console.WriteLine("--------------------");
            }
        }

        public int GetAttendanceCount()
        {
            return attendanceCount;
        }

        public void DeleteAttendance()
        {
            Console.Write("Enter Attendance ID: ");
            string id = Convert.ToString(Console.ReadLine()) ?? "";

            int index = SearchAttendance(id);

            if (index == -1)
            {
                Console.WriteLine("Attendance not found.");
                return;
            }

            for (int i = index; i < attendanceCount - 1; i++)
            {
                records[i] = records[i + 1];
            }

            attendanceCount--;

            Console.WriteLine("Attendance deleted successfully.");
        }

        public void ViewPresentList()
        {
            bool found = false;

            Console.WriteLine("PRESENT MEMBERS LIST");

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetStatus() == "Present")
                {
                    records[i].ShowAttendance();
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No present members found.");
            }
        }

        public void ViewLateList()
        {
            bool found = false;

            Console.WriteLine("LATE MEMBERS LIST");

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetStatus() == "Late")
                {
                    records[i].ShowAttendance();
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No late members found.");
            }
        }

        public void ViewDailySummary(string date)
        {
            int present = 0;
            int late = 0;
            int absent = 0;

            for (int i = 0; i < attendanceCount; i++)
            {
                if (records[i].GetDate() == date)
                {
                    if (records[i].GetStatus() == "Present")
                    {
                        present++;
                    }
                    else if (records[i].GetStatus() == "Late")
                    {
                        late++;
                    }
                    else if (records[i].GetStatus() == "Absent")
                    {
                        absent++;
                    }
                }
            }

            Console.WriteLine("DAILY ATTENDANCE SUMMARY");
            Console.WriteLine("Date: " + date);
            Console.WriteLine("Present: " + present);
            Console.WriteLine("Late: " + late);
            Console.WriteLine("Absent: " + absent);
            Console.WriteLine("Total: " + (present + late + absent));
        }

        public void ShowDailySummary()
        {
            Console.Write("Enter Date: ");
            string date = Convert.ToString(Console.ReadLine()) ?? "";

            ViewDailySummary(date);
        }
    }
}