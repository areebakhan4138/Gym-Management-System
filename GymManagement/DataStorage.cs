using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace GymManagement
{
    internal class DataStorage
    {
        private static readonly string FolderPath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "GymManagement");

        private static readonly string MemberFile =
            Path.Combine(FolderPath, "Members.json");

        private static readonly string MembershipFile =
            Path.Combine(FolderPath, "Memberships.json");

        private static readonly string PaymentFile =
            Path.Combine(FolderPath, "Payments.json");

        public static void LoadAll(
            MemberManager memberManager,
            MembershipManager membershipManager,
            PaymentManager paymentManager)
        {
            Directory.CreateDirectory(FolderPath);

            if (File.Exists(MemberFile))
            {
                var members = JsonSerializer.Deserialize<List<Member>>(
                    File.ReadAllText(MemberFile));

                if (members != null)
                    memberManager.LoadMembers(members);
            }

            if (File.Exists(MembershipFile))
            {
                var memberships = JsonSerializer.Deserialize<List<Membership>>(
                    File.ReadAllText(MembershipFile));

                if (memberships != null)
                    membershipManager.LoadMemberships(memberships);
            }

            if (File.Exists(PaymentFile))
            {
                var payments = JsonSerializer.Deserialize<List<Payment>>(
                    File.ReadAllText(PaymentFile));

                if (payments != null)
                    paymentManager.LoadPayments(payments);
            }
        }

        public static void SaveAll(
            MemberManager memberManager,
            MembershipManager membershipManager,
            PaymentManager paymentManager)
        {
            Directory.CreateDirectory(FolderPath);

            File.WriteAllText(
                MemberFile,
                JsonSerializer.Serialize(memberManager.GetAllMembers()));

            File.WriteAllText(
                MembershipFile,
                JsonSerializer.Serialize(membershipManager.GetAllMemberships()));

            File.WriteAllText(
                PaymentFile,
                JsonSerializer.Serialize(paymentManager.GetAllPayments()));
        }
    }
}