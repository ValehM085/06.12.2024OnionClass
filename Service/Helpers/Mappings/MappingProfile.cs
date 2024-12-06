using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Service.Helpers.DTOs.Account;
using Service.Helpers.DTOs.City;
using Service.Helpers.DTOs.Country;
using Service.Helpers.DTOs.Department;
using Service.Helpers.DTOs.Employee;
using Service.Helpers.DTOs.Job;
using Service.Helpers.DTOs.JobHistory;
using Service.Helpers.DTOs.Location;
using Service.Helpers.DTOs.Region;

namespace Service.Helpers.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Regions
            CreateMap<Region, RegionDto>()
                .ForMember(x=>x.CountryNames,y=>y.MapFrom(z=>z.Countries.Select(x=>x.Name)));
            CreateMap<RegionCreateDto, Region>();
            CreateMap<RegionEditDto, Region>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Countries
            CreateMap<Country,CountryDto>()
                .ForMember(x=>x.RegionName,y=>y.MapFrom(z=>z.Region.Name))
                .ForMember(x=>x.CityNames,y=>y.MapFrom(x=>x.Cities.Select(x=>x.Name)));
            CreateMap<CountryCreateDto, Country>();
            CreateMap<CountryEditDto, Country>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Cities
            CreateMap<City,CityDto>()
                .ForMember(x=>x.CountryName,y=>y.MapFrom(z=>z.Country.Name));
            CreateMap<CityCreateDto, City>();
            CreateMap<CountryEditDto, City>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Locations
            CreateMap<Location, LocationDto>()
                .ForMember(x=>x.CityName,x=>x.MapFrom(x=>x.City.Name));
            CreateMap<LocationCreateDto, Location>();
            CreateMap<LocationEditDto, Location>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Departments
            CreateMap<Department, DepartmentDto>()
                .ForMember(x=>x.StreetAddress,x=>x.MapFrom(x=>x.Location.StreetAddress));
            CreateMap<DepartmentCreateDto, Department>();
            CreateMap<DepartmentEditDto, Department>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Jobs
            CreateMap<Job, JobDto>();
            CreateMap<JobCreateDto, Job>();
            CreateMap<JobEditDto, Job>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Employees
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString("dd.MM.yyyy HH:mm")));

            CreateMap<EmployeeCreateDto, Employee>()
                .ForMember(x=>x.Image,x=>x.MapFrom(x=>x.Image.FileName));

            CreateMap<EmployeeEditDto, Employee>()
                .ForMember(x => x.Image, x => x.MapFrom(x => x.Image.FileName))
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region JobHistories
            CreateMap<JobHistory, JobHistoryDto>()
                .ForMember(x => x.EmployeeName, x => x.MapFrom(x => x.Employee.Name))
                .ForMember(x => x.DepartmentName, x => x.MapFrom(x => x.Department.Name))
                .ForMember(x => x.JobTitle, x => x.MapFrom(x => x.Job.Title));
            CreateMap<JobHistoryCreateDto, JobHistory>();
            CreateMap<JobHistoryEditDto, JobHistory>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });



            #endregion

            #region Account
            CreateMap<SignUpDto, AppUser>();
            CreateMap<AppUser, UserDto>();

            CreateMap<IdentityRole,RoleDto>()
                .ForMember(x=>x.RoleName,x=>x.MapFrom(x=>x.Name));
            #endregion
        }



    }
}
