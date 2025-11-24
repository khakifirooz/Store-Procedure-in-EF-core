

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Store_Procedure_in_EF_core.Models;
using System.Data;

using var context = new AppDB();
Employee employee = new Employee { Name = "Mehrshad", Family = "Kaki" };

SqlParameter nameParameter = new SqlParameter();
nameParameter.ParameterName = "@Name";
nameParameter.SqlDbType = SqlDbType.NVarChar;
nameParameter.Value = employee.Name;
nameParameter.Size = 100;

SqlParameter familyParameter = new SqlParameter("@Family",SqlDbType.NVarChar) { Value =  employee.Family };
SqlParameter IdParameter = new SqlParameter("@Id", SqlDbType.Int) { Direction = ParameterDirection.Output };

var result = context.Database.ExecuteSqlInterpolated($"exec InsertEmployee {nameParameter}, {familyParameter}, {IdParameter} output");
if (result > 0)
    Console.WriteLine($"Employee Id : {(int)IdParameter.Value}");

Console.ReadKey();