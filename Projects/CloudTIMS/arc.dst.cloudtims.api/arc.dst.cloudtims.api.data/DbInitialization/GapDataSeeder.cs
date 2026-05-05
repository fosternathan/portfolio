using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.DbInitialization
{
    public class GapDataSeeder: IDataSeeder
    {
        #region Public Methods

        public void Seed(ModelBuilder builder)
        {
            builder.Entity<Gap>().HasData(
                // Operations Management (OM)
                new { Id = 1,                   GroupId = 1, PositionId = 1,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 2,                   GroupId = 1, PositionId = 2,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 3,  ActivityId = 1,  GroupId = 1, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 4,  ActivityId = 1,  GroupId = 1, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 5,                   GroupId = 1, PositionId = 3,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 6,                   GroupId = 1, PositionId = 4,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 7,                   GroupId = 1, PositionId = 5,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 8,                   GroupId = 1, PositionId = 6,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 9,                   GroupId = 1, PositionId = 7,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Operations - Response
                new { Id = 10, ActivityId = 2,  GroupId = 2, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 11, ActivityId = 2,  GroupId = 2, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 12, ActivityId = 2,  GroupId = 2, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Operations - Disaster Action Team
                new { Id = 13, ActivityId = 3,  GroupId = 2, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 14, ActivityId = 3,  GroupId = 2, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 15, ActivityId = 3,  GroupId = 2, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Operations - Mass Care
                new { Id = 16,                  GroupId = 3, PositionId = 8,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 17, ActivityId = 1,  GroupId = 3, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Feeding (FF)
                new { Id = 18, ActivityId = 4,  GroupId = 3, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 19, ActivityId = 4,  GroupId = 3, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 20, ActivityId = 4,  GroupId = 3, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                
                // Sheltering (SH)
                new { Id = 21, ActivityId = 5,  GroupId = 3, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 22, ActivityId = 5,  GroupId = 3, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 23, ActivityId = 5,  GroupId = 3, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Distribution of Emergency Supplies (DES)
                new { Id = 24, ActivityId = 6,  GroupId = 3, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 25, ActivityId = 6,  GroupId = 3, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 26, ActivityId = 6,  GroupId = 3, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Reunification (REU)
                new { Id = 27, ActivityId = 7,  GroupId = 3, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 28, ActivityId = 7,  GroupId = 3, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 29, ActivityId = 7,  GroupId = 3, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Operations - Individual Disaster Care
                new { Id = 30, ActivityId = 8,  GroupId = 4, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 31, ActivityId = 8,  GroupId = 4, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 32, ActivityId = 8,  GroupId = 4, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Disaster Mental Health (DMH)
                new { Id = 33, ActivityId = 9,  GroupId = 4, PositionId = 8,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 34, ActivityId = 9,  GroupId = 4, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 35, ActivityId = 9,  GroupId = 4, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 36, ActivityId = 9,  GroupId = 4, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Disaster Health Services (DHS)
                new { Id = 37, ActivityId = 10, GroupId = 4, PositionId = 8,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 38, ActivityId = 10, GroupId = 4, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 39, ActivityId = 10, GroupId = 4, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 40, ActivityId = 10, GroupId = 4, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Operations - Recovery
                new { Id = 41,                  GroupId = 5, PositionId = 8,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Client Care Program (CARE)
                new { Id = 42, ActivityId = 11, GroupId = 5, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 43, ActivityId = 11, GroupId = 5, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 44, ActivityId = 11, GroupId = 5, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Community Recovery (CM)
                new { Id = 45, ActivityId = 12, GroupId = 5, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 46, ActivityId = 12, GroupId = 5, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 47, ActivityId = 12, GroupId = 5, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Reviewer (REV)
                new { Id = 48, ActivityId = 13, GroupId = 5, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Workforce - Staff Services
                new { Id = 49,                  GroupId = 6, PositionId = 8,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 50, ActivityId = 1,  GroupId = 6, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Training (TR)
                new { Id = 51, ActivityId = 14, GroupId = 6, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 52, ActivityId = 14, GroupId = 6, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 53, ActivityId = 14, GroupId = 6, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Local Community Volunteer (LCV)
                new { Id = 54, ActivityId = 15, GroupId = 6, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 55, ActivityId = 15, GroupId = 6, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 56, ActivityId = 15, GroupId = 6, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Staff Planning & Support (SPS)
                new { Id = 57, ActivityId = 16, GroupId = 6, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 58, ActivityId = 16, GroupId = 6, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 59, ActivityId = 16, GroupId = 6, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Event Based Volunteer (EBV)
                new { Id = 60, ActivityId = 17, GroupId = 6, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 61, ActivityId = 17, GroupId = 6, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 62, ActivityId = 17, GroupId = 6, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Staff Relations (SR)
                new { Id = 63, ActivityId = 18, GroupId = 6, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 64, ActivityId = 18, GroupId = 6, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 65, ActivityId = 18, GroupId = 6, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Logistics
                new { Id = 66,                  GroupId = 7, PositionId = 8,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 67, ActivityId = 1,  GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Facilities (FAC)
                new { Id = 68, ActivityId = 19, GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 69, ActivityId = 19, GroupId = 7, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 70, ActivityId = 19, GroupId = 7, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Transportation (TRA)
                new { Id = 71, ActivityId = 20, GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 72, ActivityId = 20, GroupId = 7, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 73, ActivityId = 20, GroupId = 7, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Supply (SU)
                new { Id = 74, ActivityId = 21, GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 75, ActivityId = 21, GroupId = 7, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 76, ActivityId = 21, GroupId = 7, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // In-Kind Donations (IKD)
                new { Id = 77, ActivityId = 22, GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 78, ActivityId = 22, GroupId = 7, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 79, ActivityId = 22, GroupId = 7, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Facilities (FAC)
                new { Id = 80, ActivityId = 23, GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 81, ActivityId = 23, GroupId = 7, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 82, ActivityId = 23, GroupId = 7, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Life, Safety & Asset Protection (LSAP)
                new { Id = 83, ActivityId = 24, GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 84, ActivityId = 24, GroupId = 7, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 85, ActivityId = 24, GroupId = 7, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
            
                // Warehousing (WH)
                new { Id = 86, ActivityId = 25, GroupId = 7, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 87, ActivityId = 25, GroupId = 7, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 88, ActivityId = 25, GroupId = 7, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Logistics - Disaster Services Technology
                new { Id = 89,                  GroupId = 8, PositionId = 8,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 90, ActivityId = 1,  GroupId = 8, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Communications (CM)
                new { Id = 91, ActivityId = 26, GroupId = 8, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 92, ActivityId = 26, GroupId = 8, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 93, ActivityId = 26, GroupId = 8, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Computer Operations (CO)
                new { Id = 94, ActivityId = 27, GroupId = 8, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 95, ActivityId = 27, GroupId = 8, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 96, ActivityId = 27, GroupId = 8, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Communications (CM)
                new { Id = 97, ActivityId = 28, GroupId = 8, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 98, ActivityId = 28, GroupId = 8, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 99, ActivityId = 28, GroupId = 8, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Customer Service (CS)
                new { Id = 100, ActivityId = 29,    GroupId = 8, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 101, ActivityId = 29,    GroupId = 8, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 102, ActivityId = 29,    GroupId = 8, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Information Planning
                new { Id = 103, ActivityId = 1,     GroupId = 9, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 104, ActivityId = 1,     GroupId = 9, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 105, ActivityId = 1,     GroupId = 9, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Disaster Assessment (DA)
                new { Id = 106, ActivityId = 30,    GroupId = 9, PositionId = 9,    Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 107, ActivityId = 30,    GroupId = 9, PositionId = 10,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 108, ActivityId = 30,    GroupId = 9, PositionId = 11,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // External Relations
                new { Id = 109, ActivityId = 31,    GroupId = 10, PositionId = 8,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 110, ActivityId = 31,    GroupId = 10, PositionId = 9,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 111, ActivityId = 31,    GroupId = 10, PositionId = 10,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 112, ActivityId = 31,    GroupId = 10, PositionId = 11,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Public Affairs (PA)
                new { Id = 113, ActivityId = 32,    GroupId = 10, PositionId = 8,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 114, ActivityId = 32,    GroupId = 10, PositionId = 9,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 115, ActivityId = 32,    GroupId = 10, PositionId = 10,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 116, ActivityId = 32,    GroupId = 10, PositionId = 11,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Community Engagement & Partnerships (CEP)
                new { Id = 117, ActivityId = 33,    GroupId = 10, PositionId = 8,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 118, ActivityId = 33,    GroupId = 10, PositionId = 9,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 119, ActivityId = 33,    GroupId = 10, PositionId = 10,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 120, ActivityId = 33,    GroupId = 10, PositionId = 11,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Advanced Public Affairs Team (APAT)
                new { Id = 121, ActivityId = 34,    GroupId = 10, PositionId = 8,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 122, ActivityId = 34,    GroupId = 10, PositionId = 9,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 123, ActivityId = 34,    GroupId = 10, PositionId = 10,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 124, ActivityId = 34,    GroupId = 10, PositionId = 11,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // External Relations
                new { Id = 125, ActivityId = 35,    GroupId = 10, PositionId = 8,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 126, ActivityId = 35,    GroupId = 10, PositionId = 9,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 127, ActivityId = 35,    GroupId = 10, PositionId = 10,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 128, ActivityId = 35,    GroupId = 10, PositionId = 11,  Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },

                // Finance
                new { Id = 129,                     GroupId = 11, PositionId = 8,   Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") }
            );
        }

        #endregion
    }
}
