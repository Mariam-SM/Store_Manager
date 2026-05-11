using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Infrastructure.Data.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    //[Migration("20260421000000_AddUserWithRoleView")]
    public partial class AddUserWithRolesView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW vw_UsersWithRoles");

            migrationBuilder.Sql(@"
            CREATE VIEW vw_UsersWithRoles AS
            SELECT 
                u.Id, 
                u.FullName, 
                u.Email, 
                u.UserName, 
                u.CreatedAt, 
                u.IsActive,
                STRING_AGG(r.Name, ',') AS RoleNames
            FROM AspNetUsers u 
            LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId
            LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id
            GROUP BY u.Id, u.FullName, u.Email, u.UserName, u.CreatedAt, u.IsActive
        ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.Sql("DROP VIEW vw_UsersWithRoles");

            migrationBuilder.Sql(@"
            CREATE VIEW vw_UsersWithRoles AS
            SELECT 
                u.Id, u.FullName, u.Email, u.UserName, u.CreatedAt, u.IsActive,
                r.Name AS RoleName
            FROM AspNetUsers u 
            LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId
            LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id
        ");
        }
    }
}
