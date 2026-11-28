namespace DG.Repo.Migrations
{
    using DG.Entities;
    using DG.Common;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    public sealed class Configuration : DbMigrationsConfiguration<DG.Repo.SCHMDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "SCHM.Repo.Migrations.Configuration";
        }

        protected override void Seed(DG.Repo.SCHMDbContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method 
            //  to avoid creating duplicate seed data.

            //  to avoid creating duplicate seed data.
            //#region role seed
            //var seedRoles = new List<UserRole>
            //{
            //    new UserRole {RoleName = "Administrator", Status = 2},
            //    new UserRole {RoleName = "Admin", Status = 1},
            //    new UserRole {RoleName = "Manager", Status = 1},
            //    new UserRole {RoleName = "Logistics", Status = 1},
            //    new UserRole {RoleName = "Administration and HR", Status = 1},
            //};
            //seedRoles.ForEach(s => context.UserRoles.AddOrUpdate(r => r.RoleName, s));
            //context.SaveChanges();
            //var seedRolePermissionList = new List<UserRolePermission>
            //{
            //    new UserRolePermission{RoleId = context.UserRoles.FirstOrDefault(x => x.RoleName == "Administrator").Id, Permission = "Global_SupAdmin"},

            //};
            //seedRolePermissionList.ForEach(s => context.UserRolePermissions.AddOrUpdate(u => u.Permission, s));
            //context.SaveChanges();
            //#endregion
            //#region company seed
            //var company = new List<Company>
            //{
            //    new Company{ Name="Swiss Colours Bangladesh Ltd.", Address="House # 56/A, Road # 3/A, Dhanmondi, Dhaka-1209, Bangladesh", Phone="8802-58615104, 58612154, 58612573",FaxNo="880-2-9613723, 9662337", Email="" ,Status=1}
            //};
            //company.ForEach(s => context.Companies.AddOrUpdate(u => u.Name, s));
            //context.SaveChanges();
            //#endregion
            //#region password Policy seed
            //var passwordPolicyConfig = new List<PasswordPolicyConfig>
            //{
            //    new PasswordPolicyConfig{UserType="Admin",MinLegth=5,MaxLegth=7,PasswordExpire=90,SessionOutTime=20,LockUnathorizeAccess=10,RequiredNumericChar=false,RequireSpecialChar=false,RequireUpperCase=false,RequireLowerCase=false},
            //    new PasswordPolicyConfig{UserType="Manager",MinLegth=5,MaxLegth=7,PasswordExpire=90,SessionOutTime=20,LockUnathorizeAccess=10,RequiredNumericChar=false,RequireSpecialChar=false,RequireUpperCase=false,RequireLowerCase=false},
                
            //};
            //passwordPolicyConfig.ForEach(s => context.PasswordPolicyConfigs.AddOrUpdate(u => u.UserType, s));
            //context.SaveChanges();
            //#endregion
            //#region Department seed
            //var depts = new List<GeneralConfig>
            //            {
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Admin"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Credit Analyst"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Finance"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Laboratoty"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Loan Management"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Logisties"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Management"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Department.ToString(),Status=(byte)EnumGeneralConfigKey.Department,ConfigValue = "Sales & Marketing"},

            //            };
            //depts.ForEach(s => context.GeneralConfigs.AddOrUpdate(p => p.ConfigValue, s));
            //context.SaveChanges();
            //#endregion
            //#region Designation seed
            //var designations = new List<GeneralConfig>
            //            {
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "Manager"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "Asst. manager"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "COO"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "Sr. Executive"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "Executive"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "Officer"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "Managing Director"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "AGM"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "DGM"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Designation.ToString(),Status=(byte)EnumGeneralConfigKey.Designation,ConfigValue = "Executive Director"},


            //            };
            //designations.ForEach(s => context.GeneralConfigs.AddOrUpdate(p => p.ConfigValue, s));
            //context.SaveChanges();
            //#endregion
            //#region users seed
            //var users = new List<User>
            //{
            //    new User { Name="Administrator",UserName = "admin",Password = "827ccb0eea8a706c4c34a16891f84e7b",RoleId = context.UserRoles.FirstOrDefault(x => x.RoleName == "Administrator").Id,SupUser = true, Status=2,UserType="Admin",LastPassChangeDate = DateTime.Now,PasswordChangedCount=1,EmployeeType="Permanent"},//12345
            //    new User { Name="Development",UserName = "dev",Password = "827ccb0eea8a706c4c34a16891f84e7b",RoleId = context.UserRoles.FirstOrDefault(x => x.RoleName == "Administrator").Id,SupUser = true, Status=2,UserType="Admin",LastPassChangeDate = DateTime.Now,PasswordChangedCount=1,EmployeeType="Permanent"}, //12345
            //    new User { Name="Md. Rasel Parvez",UserName = "rasel",Email="parvez@swisscolours.com",MobileNumber="01713248123",PresentAddress="19 Mistreetola, Uttar Badda, Dhaka",PermanentAddress="19 Mistreetola, Uttar Badda, Dhaka",Gender="Male",Password = "827ccb0eea8a706c4c34a16891f84e7b",RoleId = context.UserRoles.FirstOrDefault(x => x.RoleName == "Admin").Id,SupUser = false, Status=1,UserType="Admin",LastPassChangeDate = DateTime.Now,PasswordChangedCount=1,EmployeeType="Permanent"}, //12345
            //    new User { Name="Dipu",UserName = "dipu",Email="	dipu@swisscolours.com",Gender="Male",Password = "8af891f2828e5df18e46e9fd63bfd290",RoleId = context.UserRoles.FirstOrDefault(x => x.RoleName == "Logistics").Id,SupUser = false, Status=1,UserType="Admin",LastPassChangeDate = DateTime.Now,PasswordChangedCount=1,EmployeeType="Permanent"}, //12345
            //    new User { Name="Kamran Meerza",UserName = "kamran",Email="meerza@swisscolours.com",Gender="Male",Password = "3de7a32697731a89c78fa6312a6258b4",RoleId = context.UserRoles.FirstOrDefault(x => x.RoleName == "Administration and HR").Id,SupUser = false, Status=1,UserType="Admin",LastPassChangeDate = DateTime.Now,PasswordChangedCount=1,EmployeeType="Permanent",}, //12345
            //};
            //users.ForEach(s => context.Users.AddOrUpdate(u => u.UserName, s));
            //context.SaveChanges();
            //#endregion
            //#region country seed
            //var countries = new List<GeneralConfig>
            //            {
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue = "Afghanistan"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Argentina" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Australia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Austria" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Bahrain" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Bangladesh" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Belgium" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Bermuda" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Bhutan" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Bolivia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Brazil" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Cameroon" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Canada" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Chile" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "China" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Colombia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Costa Rica" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Cuba" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Cyprus" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Denmark" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Ecuador" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Egypt" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Finland" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "France" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Germany" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Greece" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Honduras" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Hong Kong" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Hungary" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "India" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Indonesia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Iran" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Iraq" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Ireland" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Israel" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Italy" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Ivory Coast" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Jamaica" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Japan" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Jordan" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Kenya" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Korea" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Kuwait" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Lebanon" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Malaysia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Maldives" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Mexico" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Nepal" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Netherlands" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "New Zealand" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Nigeria" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Norway" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Oman" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Pakistan" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Palestine" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Paraguay" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Peru" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Poland" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Portugal" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Qatar" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Romania" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Russia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Saudi Arabia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Serbia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Singapore" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Slovenia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Somalia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "South Africa" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Spain" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Sri Lanka" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Sudan" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Sweden" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Switzerland" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Taiwan" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Thailand" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Tunisia" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Turkey" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Ukraine" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "United Kingdom (UK)" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "United State Of Ameria (USA)" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Uruguay" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Venezuela" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Vietnam" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Yemen" },
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.CountryMaster.ToString(),Status=(byte)EnumGeneralConfigKey.CountryMaster,ConfigValue= "Zimbabwe" }

            //            };
            //countries.ForEach(s => context.GeneralConfigs.AddOrUpdate(p =>p.ConfigValue, s));
            //context.SaveChanges();
            //#endregion
            //#region Agent seed
            //var agents = new List<GeneralConfig>
            //            {
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Leveling Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Acid Buffer"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Anti-creasing Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Brightening Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Buffering Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Disperse Dyes"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Finishing Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Fixing Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Optical Brightening Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Reactive Dyes"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Sequestering Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Silicone Softener"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Softening Agent"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Vat Dyes"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Washing and Cleaning preparation"},
            //                new GeneralConfig {ConfigKey=EnumGeneralConfigKey.Agent.ToString(),Status=(byte)EnumGeneralConfigKey.Agent,ConfigValue = "Wetting Agent"},
                           
            //            };
            //agents.ForEach(s => context.GeneralConfigs.AddOrUpdate(p => p.ConfigValue, s));
            //context.SaveChanges();
            //#endregion
            //#region currency seed
            //var currencies = new List<Currency>
            //            {
            //                 new Currency {CurrencyCode = "BDT",Symbol = "?"},
            //                new Currency {CurrencyCode = "CNY",Symbol = "¥"},
            //                new Currency {CurrencyCode = "EUR",Symbol = ""},
            //                new Currency {CurrencyCode = "GBP",Symbol = "£"},
            //                new Currency {CurrencyCode = "INR",Symbol = "?"},
            //                new Currency {CurrencyCode = "USD",Symbol = "$"},
            //                new Currency {CurrencyCode = "CHF",Symbol = "CHF"},
            //                new Currency {CurrencyCode = "SGD",Symbol = "S$"}

            //            };
            //currencies.ForEach(s => context.Currencies.AddOrUpdate(p => p.CurrencyCode, s));
            //context.SaveChanges();
            //#endregion
            //#region unit seed
            //var units = new List<MeasuremnentUnit>
            //            {

            //                 new MeasuremnentUnit {UnitName = "Dozen"},
            //                 new MeasuremnentUnit {UnitName = "Feet"},
            //                 new MeasuremnentUnit {UnitName = "Inch"},
            //                 new MeasuremnentUnit {UnitName = "Kg"},
            //                 new MeasuremnentUnit {UnitName = "Litre"},
            //                 new MeasuremnentUnit {UnitName = "Meter"},
            //                 new MeasuremnentUnit {UnitName = "Packet"},
            //                 new MeasuremnentUnit {UnitName = "Pcs"},
            //                 new MeasuremnentUnit {UnitName = "Ream"},
            //                 new MeasuremnentUnit {UnitName = "Square Feet"},
            //                 new MeasuremnentUnit {UnitName = "Square Meter"},
            //                 new MeasuremnentUnit {UnitName = "Yard"},
            //                 new MeasuremnentUnit {UnitName = "Pair"},

            //            };
            //units.ForEach(s => context.MeasuremnentUnits.AddOrUpdate(p => p.UnitName, s));
            //context.SaveChanges();
            //#endregion
            //#region Customers seed
            //var customers = new List<Customer>
            //{
            //    new Customer(){Name="Huntsman (Singapore) Pte. Ltd.",HOAddress="152 Beach Road # 29-00 Gateway East, Singapore 189721",BangladeshBankRegistrationNo="EC/DA/INV/729/282/97 dated 15-01-97",ImportRegistrationNo="B18522",IsSeller=true},
            //    new Customer(){Name="Swiss Trading Limited.",HOAddress="138 Bangsal Toad Dhaka Bangladesh",Phone= "02-9662337",FaxNo="9613723",Email="colours@bol-online.com",BangladeshBankRegistrationNo="EC/DA/INV/729/282/97 dated 15-01-97",ImportRegistrationNo="B18522",IsSeller=true},
            //    new Customer(){Name="Taha Chemicals Ltd",HOAddress="138 Bangsal Toad Dhaka Bangladesh",Phone= "02-9662337",FaxNo="9613723",Email="colours@bol-online.com",BangladeshBankRegistrationNo="EC/DA/INV/729/282/97 dated 15-01-97",ImportRegistrationNo="B18522",IsSeller=true}
            //};

            //customers.ForEach(c => context.Customers.AddOrUpdate(u => u.Name, c));
            //context.SaveChanges();
            //#endregion
            //#region Manufacturer seed
            //var manufacturer = new List<Manufacturer>
            //{
            //    new Manufacturer(){Name="Huntsman (Singapore) Pte. Ltd.",Address="152 Beach Road # 29-00 Gateway East, Singapore 189721",  Email = "HM@yahoo.com",Phone = "+009",Status=1},
            //};
            //manufacturer.ForEach(c => context.Manufacturers.AddOrUpdate(u => u.Name, c));
            //context.SaveChanges();
            //#endregion
            //#region drivers seed
            //var drivers = new List<Driver>
            //{
            //    new Driver(){Name="Motiur Hasan",ShortName="Motiur",FatherName="Razak",MotherName="sarmin",Email="",MobileNumber="",EmergencyContNumber="",Gender="Male",JoiningDate=new DateTime(2019,8,25),BirthDate=new DateTime(2009,1,26),Status=1},
            //};

            //drivers.ForEach(c => context.Drivers.AddOrUpdate(u => u.Name, c));
            //context.SaveChanges();
            //#endregion
            //#region payment Terms seed
            //var paymentTerms = new List<PaymentTerms>
            //{
            //    new PaymentTerms(){TermsName="CFR 90 Days",Incoterms="CFR",TermsDetails="Payment by confirmed irrevocable letter of credit in favour of",Status=1},
            //    new PaymentTerms(){TermsName="CPT 90 Days",Incoterms="CPT",TermsDetails="Payment by confirmed irrevocable letter of credit in favour of",Status=1},
            //    new PaymentTerms(){TermsName="FOB 90 Days",Incoterms="FOB",TermsDetails="Payment by confirmed irrevocable letter of credit in favour of",Status=1},
            //};

            //paymentTerms.ForEach(c => context.PaymentTerms.AddOrUpdate(u => u.TermsName, c));
            //context.SaveChanges();
            //#endregion

            //#region Dental seed
            var adminRole = context.UserRoles.FirstOrDefault(x => x.RoleName == "Administrator");
            if (adminRole == null)
            {
                adminRole = new UserRole { RoleName = "Administrator", Status = 1 };
                context.UserRoles.Add(adminRole);
                context.SaveChanges();
            }

            foreach (var permission in new[] { "Global_SupAdmin", "Dental_Patient_Operation", "Dental_Configuration" })
            {
                if (!context.UserRolePermissions.Any(x => x.RoleId == adminRole.Id && x.Permission == permission))
                {
                    context.UserRolePermissions.Add(new UserRolePermission { RoleId = adminRole.Id, Permission = permission });
                }
            }
            context.SaveChanges();

            if (!context.PasswordPolicyConfigs.Any(x => x.UserType == "Admin"))
            {
                context.PasswordPolicyConfigs.Add(new PasswordPolicyConfig
                {
                    UserType = "Admin",
                    MinLegth = 5,
                    MaxLegth = 7,
                    PasswordExpire = 90,
                    SessionOutTime = 20,
                    LockUnathorizeAccess = 10,
                    RequiredNumericChar = false,
                    RequireSpecialChar = false,
                    RequireUpperCase = false,
                    RequireLowerCase = false,
                    Status = 1
                });
                context.SaveChanges();
            }

            if (!context.Companies.Any(x => x.Name == "Dental Gallery"))
            {
                context.Companies.Add(new Company
                {
                    Name = "Dental Gallery",
                    Address = "Kallyanpur",
                    Status = 1
                });
                context.SaveChanges();
            }

            if (!context.Users.Any(x => x.UserName == "dev"))
            {
                context.Users.Add(new User
                {
                    Name = "Developer",
                    UserName = "dev",
                    Password = "827ccb0eea8a706c4c34a16891f84e7b", // MD5 hash of "12345"
                    RoleId = adminRole.Id,
                    UserType = "Admin",
                    SupUser = true,
                    Status = 1,
                    LastPassChangeDate = DateTime.Now,
                    PasswordChangedCount = 1,
                    EmployeeType = "Permanent"
                });
                context.SaveChanges();
            }

            var syndromeConfigs = new[]
            {
                new { Name = "Are you sensitive to any medicine?", DisplayOrder = 1, IsQuestionType = true },
                new { Name = "Have you had severe pain or bleeding after extraction?", DisplayOrder = 2, IsQuestionType = true },
                new { Name = "Do your gums bleed when you brush your teeth?", DisplayOrder = 3, IsQuestionType = true },
                new { Name = "Do you faint easily?", DisplayOrder = 4, IsQuestionType = true },
                new { Name = "Do you suffer from stomach trouble?", DisplayOrder = 5, IsQuestionType = true },
                new { Name = "Are you taking medicine at the present time?", DisplayOrder = 6, IsQuestionType = true },
                new { Name = "Do you have any prosthesis?", DisplayOrder = 7, IsQuestionType = true },
                new { Name = "Asthma", DisplayOrder = 1, IsQuestionType = false },
                new { Name = "Hypertension", DisplayOrder = 2, IsQuestionType = false },
                new { Name = "Rheumatic Fever", DisplayOrder = 3, IsQuestionType = false },
                new { Name = "Bleeding Disorders", DisplayOrder = 4, IsQuestionType = false },
                new { Name = "Tuberculosis", DisplayOrder = 5, IsQuestionType = false },
                new { Name = "Anaemia", DisplayOrder = 6, IsQuestionType = false },
                new { Name = "Heart Trouble", DisplayOrder = 7, IsQuestionType = false },
                new { Name = "Diabetes", DisplayOrder = 8, IsQuestionType = false },
                new { Name = "Hepatitis", DisplayOrder = 9, IsQuestionType = false },
                new { Name = "Kidney Trouble", DisplayOrder = 10, IsQuestionType = false },
                new { Name = "Allergies", DisplayOrder = 11, IsQuestionType = false },
                new { Name = "Pregnant", DisplayOrder = 12, IsQuestionType = false },
                new { Name = "Cancer", DisplayOrder = 13, IsQuestionType = false }
            };
            foreach (var syndrome in syndromeConfigs)
            {
                if (!context.PatientSyndromeConfigurations.Any(x => x.Name == syndrome.Name))
                {
                    context.PatientSyndromeConfigurations.Add(new PatientSyndromeConfiguration
                    {
                        Name = syndrome.Name,
                        DisplayOrder = syndrome.DisplayOrder,
                        IsQuestionType = syndrome.IsQuestionType,
                        IsActive = true,
                        Status = 1
                    });
                }
            }
            context.SaveChanges();
            //#endregion

            if (!context.Branches.Any(x => !x.IsDeleted))
            {
                context.Branches.Add(new Branch
                {
                    Name = "Main Clinic",
                    IsActive = true,
                    Status = 1
                });
                context.SaveChanges();
            }

            var defaultBranchId = context.Branches.Where(x => !x.IsDeleted).Select(x => x.Id).FirstOrDefault();
            if (defaultBranchId > 0)
            {
                context.Database.ExecuteSqlCommand(
                    "UPDATE dbo.Users SET BranchId = {0} WHERE BranchId IS NULL AND SupUser = 0 AND IsDeleted = 0",
                    defaultBranchId);
                context.Database.ExecuteSqlCommand(
                    "UPDATE dbo.Patients SET BranchId = {0} WHERE BranchId IS NULL AND IsDeleted = 0",
                    defaultBranchId);
                context.Database.ExecuteSqlCommand(
                    "UPDATE dbo.DentalPatientOperations SET BranchId = {0} WHERE BranchId IS NULL AND IsDeleted = 0",
                    defaultBranchId);
            }

            var expenseCategories = new[]
            {
                new { Name = "Rent", DisplayOrder = 1 },
                new { Name = "Salary", DisplayOrder = 2 },
                new { Name = "Utility", DisplayOrder = 3 },
                new { Name = "Supplies", DisplayOrder = 4 },
                new { Name = "Other", DisplayOrder = 5 }
            };
            foreach (var category in expenseCategories)
            {
                if (!context.ExpenseCategories.Any(x => x.Name == category.Name && !x.IsDeleted))
                {
                    context.ExpenseCategories.Add(new ExpenseCategory
                    {
                        Name = category.Name,
                        DisplayOrder = category.DisplayOrder,
                        IsActive = true,
                        Status = 1
                    });
                }
            }
            context.SaveChanges();

            var medicines = new[]
            {
                new { Name = "Amoxicillin", Strength = "500 mg", DisplayOrder = 1 },
                new { Name = "Metronidazole", Strength = "400 mg", DisplayOrder = 2 },
                new { Name = "Ibuprofen", Strength = "400 mg", DisplayOrder = 3 },
                new { Name = "Paracetamol", Strength = "500 mg", DisplayOrder = 4 },
                new { Name = "Chlorhexidine mouthwash", Strength = "", DisplayOrder = 5 }
            };
            foreach (var medicine in medicines)
            {
                if (!context.MedicineConfigurations.Any(x => x.Name == medicine.Name && !x.IsDeleted))
                {
                    context.MedicineConfigurations.Add(new MedicineConfiguration
                    {
                        Name = medicine.Name,
                        Strength = medicine.Strength,
                        DisplayOrder = medicine.DisplayOrder,
                        IsActive = true,
                        Status = 1
                    });
                }
            }

            var advices = new[]
            {
                new { Name = "Warm saline gargle 3–4 times daily", DisplayOrder = 1 },
                new { Name = "Soft / liquid diet for 24 hours", DisplayOrder = 2 },
                new { Name = "Avoid smoking and alcohol", DisplayOrder = 3 },
                new { Name = "Complete the full course of medicine", DisplayOrder = 4 },
                new { Name = "Follow up after 7 days or earlier if pain increases", DisplayOrder = 5 }
            };
            foreach (var advice in advices)
            {
                if (!context.AdviceConfigurations.Any(x => x.Name == advice.Name && !x.IsDeleted))
                {
                    context.AdviceConfigurations.Add(new AdviceConfiguration
                    {
                        Name = advice.Name,
                        DisplayOrder = advice.DisplayOrder,
                        IsActive = true,
                        Status = 1
                    });
                }
            }
            context.SaveChanges();
        }
    }
}