//using ClosedXML.Excel;
//using FastMember;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using NQDI.Dashboard.Application.Dto;
//using NQDI.Dashboard.Application.Dto.Auth;
//using NQDI.Dashboard.Application.Dto.UserDto;
//using NQDI.Dashboard.Application.Mapper;
//using NQDI.Dashboard.Application.Services.Interfaces;
//using NQDI.Dashboard.Core;
//using NQDI.Dashboard.Core.Global;
//using NQDI.Dashboard.Core.Global.Enum;
//using NQDI.Dashboard.Core.Notifications;
//using NQDI.Dashboard.Infrastructure.Repositories.Auth;
//using NQDI.Dashboard.Core.UnitOfWork;
//using NQDI.Dashboard.Infrastructure.Identity;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using System.Threading.Tasks;
//using System.Web;
//namespace NQDI.Admin.Application.Services
//{
//	public class UserService : IUserService
//	{
//		private readonly RoleManager<ApplicationRole> roleManager;
//		//private readonly ApplicationUserManager userManager;
//		private readonly IUnitOfWork unitOfWork;
//		private readonly IUserRoleRepository<IdentityUserRole<string>> userRole;
//		private readonly GlobalInfo globalInfo;
//		private readonly IPasswordHasher<ApplicationUser> passwordHasher;
//		private readonly AppSettingsConfiguration appSettings;
//		private readonly IMailSender mailSender;
//		public UserService(//ApplicationUserManager userManager
//			  RoleManager<ApplicationRole> roleManager
//			, IUnitOfWork unitOfWork
//			, IUserRoleRepository<IdentityUserRole<string>> userRole
//			, GlobalInfo globalInfo
//			, IPasswordHasher<ApplicationUser> passwordHasher
//			, AppSettingsConfiguration appSettings
//			, IMailSender mailSender
//			)
//		{
//			//this.userManager = userManager;
//			this.roleManager = roleManager;
//			this.unitOfWork = unitOfWork;
//			this.userRole = userRole;
//			this.globalInfo = globalInfo;
//			this.passwordHasher = passwordHasher;
//			this.appSettings = appSettings;
//			this.mailSender = mailSender;
//		}
//		//public virtual async Task<PagingResultDto<UserAllDto>> GetAll(UserPagingInputDto PagingInputDto)
//		//{
//		//	var query = userManager.Users.Include(u => u.Department).Include(u => u.Manager).Include(x => x.UserRoles).AsQueryable();
//		//	if (PagingInputDto.Filter != null)
//		//	{
//		//		var filter = PagingInputDto.Filter;
//		//		query = query
//		//			.Where(u => u.UserName.Contains(filter) ||
//		//			u.Email.Contains(filter) ||
//		//			u.FullName.Contains(filter) ||
//		//			u.PhoneNumber.Contains(filter));
//		//	}
//		//	if (PagingInputDto.DepartmentId != null)
//		//	{
//		//		query = query.Where(u => u.DepartmentId == PagingInputDto.DepartmentId);
//		//	}
//		//	if (PagingInputDto.PhoneNumber != null)
//		//	{
//		//		query = query.Where(u => u.PhoneNumber.Contains(PagingInputDto.PhoneNumber));
//		//	}
//		//	if (PagingInputDto.Email != null)
//		//	{
//		//		query = query.Where(u => u.Email.ToLower().Contains(PagingInputDto.Email));
//		//	}
//		//	if (PagingInputDto.UserName != null)
//		//	{
//		//		query = query.Where(u => u.UserName.ToLower().Contains(PagingInputDto.UserName));
//		//	}
//		//	var total = await query.CountAsync();
//		//	var order = query.OrderBy(PagingInputDto.OrderByField + " " + PagingInputDto.OrderType);
//		//	var page = order.Skip(PagingInputDto.PageNumber * PagingInputDto.PageSize - PagingInputDto.PageSize).Take(PagingInputDto.PageSize);
//		//	var list = MapperObject.Mapper.Map<IList<UserAllDto>>(await page.ToListAsync());
//		//	foreach (var item in list)
//		//	{
//		//		var u = page.ToList().FirstOrDefault(x => x.Id == item.Id);
//		//		item.IsAdmin = u.UserRoles.Any(r => r.IsAdmin == true);
//		//	}
//		//	var response = new PagingResultDto<UserAllDto>
//		//	{
//		//		Result = list,
//		//		Total = total
//		//	};
//		//	return response;
//		//}
//		//public async Task<UserDto> GetById(string id)
//		//{
//		//	var entity = await userManager.Users
//		//		.Include(x => x.UserRoles)
//		//		.FirstOrDefaultAsync(x => x.Id == id);
//		//	var response = MapperObject.Mapper.Map<UserDto>(entity);
//		//	return response;
//		//}
//		//public async Task<UserDto> GetByIdWithoutChildren(string id)
//		//{
//		//	var entity = await userManager.Users
//		//		.FirstOrDefaultAsync(x => x.Id == id);
//		//	var response = MapperObject.Mapper.Map<UserDto>(entity);
//		//	return response;
//		//}
//		//public async Task Delete(string id)
//		//{
//		//	var user = await userManager.FindByIdAsync(id);
//		//	user.IsDeleted = true;
//		//	await userManager.UpdateAsync(user);
//		//}
//		//public async Task UndoDelete(string id)
//		//{
//		//	var user = await userManager.FindByIdAsync(id);
//		//	user.IsDeleted = false;
//		//	await userManager.UpdateAsync(user);
//		//}
//		//public async Task HardDelete(string id)
//		//{
//		//	var user = await userManager.FindByIdAsync(id);
//		//	await userManager.DeleteAsync(user);
//		//}
//		//public async Task<UserDto> Create(UserDto input)
//		//{
//		//	var userExists = await userManager.FindByEmailAsync(input.Email);
//		//	if (userExists != null)
//		//		throw new AppException(ExceptionEnum.RecordAlreadyExist);
//		//	//ApplicationUser user = new()
//		//	//{
//		//	//    Email = input.Email,
//		//	//    SecurityStamp = Guid.NewGuid().ToString(),
//		//	//    UserName = input.UserName
//		//	//};
//		//	var user = MapperObject.Mapper.Map<ApplicationUser>(input);
//		//	unitOfWork.BeginTran();
//		//	//saving user
//		//	var result = await userManager.CreateAsync(user, input.Password);
//		//	if (!result.Succeeded)
//		//	{
//		//		//DuplicateUserName
//		//		if (result.Errors.ToList()[0].Code == "DuplicateUserName")
//		//			throw new AppException(ExceptionEnum.DuplicateUserName);
//		//		if (result.Errors.ToList()[0].Code == "PasswordTooShort")
//		//			throw new AppException(ExceptionEnum.PasswordTooShort);
//		//		if (result.Errors.ToList()[0].Code == "PasswordRequiresUpper")
//		//			throw new AppException(ExceptionEnum.PasswordRequiresUpper);
//		//		if (result.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
//		//			throw new AppException(ExceptionEnum.PasswordRequiresNonAlphanumeric);
//		//		if (result.Errors.ToList()[0].Code == "PasswordRequiresDigit")
//		//			throw new AppException(ExceptionEnum.PasswordRequiresDigit);
//		//		if (result.Errors.ToList()[0].Code == "PasswordRequiresLower")
//		//			throw new AppException(ExceptionEnum.PasswordRequiresLower);
//		//		throw new AppException(ExceptionEnum.RecordCreationFailed);
//		//	}
//		//	input.Id = user.Id;
//		//	//saving userRoles
//		//	var userRoles = MapperObject.Mapper.Map<List<IdentityUserRole<string>>>(input.UserRoles);
//		//	foreach (var role in userRoles)
//		//	{
//		//		role.UserId = user.Id;
//		//		if (await roleManager.FindByIdAsync(role.RoleId) == null)
//		//			throw new AppException(ExceptionEnum.RecordNotExist);
//		//	}
//		//	await userRole.AddRangeAsync(userRoles);
//		//	await unitOfWork.CompleteAsync();
//		//	unitOfWork.CommitTran();
//		//	return input;
//		//}
//		//public async Task<UserUpdateDto> Update(UserUpdateDto input)
//		//{
//		//	var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == input.Id);
//		//	if (entity == null)
//		//		throw new AppException(ExceptionEnum.RecordNotExist);
//		//	MapperObject.Mapper.Map(input, entity);
//		//	unitOfWork.BeginTran();
//		//	//saving user
//		//	var result = await userManager.UpdateAsync(entity);
//		//	if (!result.Succeeded)
//		//		throw new AppException(ExceptionEnum.RecordUpdateFailed);
//		//	//**saving userRoles
//		//	//add new user roles
//		//	var exsitedRolesIds = await userRole.GetUserRoleIdsByUserID(input.Id);
//		//	if (input.UserRoles == null) input.UserRoles = new List<UserRoleDto>();
//		//	var newAddedRoles = MapperObject.Mapper.Map<List<IdentityUserRole<string>>>(input.UserRoles.Where(x => !exsitedRolesIds.Contains(x.RoleId)));
//		//	newAddedRoles.ForEach(x => x.UserId = input.Id);
//		//	await userRole.AddRangeAsync(newAddedRoles);
//		//	//delete removed roles
//		//	var rolesIds = input.UserRoles.Select(x => x.RoleId).ToArray();
//		//	var removedRoles = await userRole.GetRemovedUserRoleIdsByUserID(input.Id, rolesIds);
//		//	await userRole.DeleteAsync(removedRoles.AsEnumerable());
//		//	//**
//		//	await unitOfWork.CompleteAsync();
//		//	unitOfWork.CommitTran();
//		//	return input;
//		//}
//		//public async Task<UserUpdateDto> UpdateWithoutChildren(UserUpdateDto input)
//		//{
//		//	var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == input.Id);
//		//	if (entity == null)
//		//		throw new AppException(ExceptionEnum.RecordNotExist);
//		//	MapperObject.Mapper.Map(input, entity);
//		//	//saving user
//		//	var result = await userManager.UpdateAsync(entity);
//		//	if (!result.Succeeded)
//		//		throw new AppException(ExceptionEnum.RecordUpdateFailed);
//		//	await unitOfWork.CompleteAsync();
//		//	return input;
//		//}
//		//public async Task ForgetPassword(string userId)
//		//{
//		//	var user = await userManager.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id.Equals(userId));
//		//	if (user == null)
//		//		throw new AppException(ExceptionEnum.RecordNotExist);
//		//	var token = await userManager.GeneratePasswordResetTokenAsync(user);
//		//	string url = appSettings.JWT.Audience + "/login/forgetpassword/" + HttpUtility.UrlEncode(user.Id) + "/" + HttpUtility.UrlEncode(token);
//		//	await mailSender.SendMailAsync(user.Id, "Forget Your Password", "link will expired after 24 hours", url);
//		//}
//		//public async Task<bool> ConfirmForgetPassword(ForgetPasswordDto input)
//		//{
//		//	var user = await userManager.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == input.UserId);
//		//	if (user == null)
//		//		throw new AppException(ExceptionEnum.RecordNotExist);
//		//	var result = await userManager.ResetPasswordAsync(user, input.Token, input.Password);
//		//	return result.Succeeded;
//		//}
//		//public async Task<bool> ResetPassword(ResetPasswordDto input)
//		//{
//		//	var user = await userManager.FindByIdAsync(globalInfo.UserId);
//		//	if (user == null)
//		//		throw new AppException(ExceptionEnum.RecordNotExist);
//		//	if (!await userManager.CheckPasswordAsync(user, input.OldPassword))
//		//		throw new AppException(ExceptionEnum.WrongCredentials);
//		//	var token = await userManager.GeneratePasswordResetTokenAsync(user);
//		//	var result = await userManager.ResetPasswordAsync(user, token, input.NewPassword);
//		//	if (!result.Succeeded)
//		//		throw new AppException(ExceptionEnum.RecordUpdateFailed);
//		//	return true;
//		//}
//		//public async Task<SessionDto> GetUserSession()
//		//{
//		//	var (user, permissions) = await userManager.GetUserSession(globalInfo.UserId);
//		//	var response = MapperObject.Mapper.Map<SessionDto>(user);
//		//	response.Permissions = permissions;
//		//	return response;
//		//}
//		//public async Task<UserAllDto[]> GetUsersPermission(string permission)
//		//{
//		//	var users = await userManager.GetUsersPermission(permission);
//		//	var response = MapperObject.Mapper.Map<UserAllDto[]>(users);
//		//	return response;
//		//}
//		//public async Task<UserAllDto[]> GetUsersDepartment(long departmentId)
//		//{
//		//	var users = await userManager.GetUsersDepartment(departmentId);
//		//	var response = MapperObject.Mapper.Map<UserAllDto[]>(users);
//		//	return response;
//		//}
//		//public async Task StopUser(string userId)
//		//{
//		//	var entity = await userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
//		//	if (entity == null)
//		//		throw new AppException(ExceptionEnum.RecordNotExist);
//		//	entity.IsStopped = true;
//		//	await unitOfWork.CompleteAsync();
//		//}
//		//public async Task<byte[]> ExportAll(UserPagingInputDto pagingInputDto)
//		//{
//		//	List<UserAllDto> userDto = await GetAllData(pagingInputDto, true);
//		//	DataTable table = GenerateDatatable(userDto);
//		//	XLWorkbook wb = new XLWorkbook();
//		//	wb.Worksheets.Add(table, "Sheet 1");
//		//	string filename = "ExportResult_" + DateTime.Now.Ticks.ToString() + ".xlsx";
//		//	var filePath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot", filename);
//		//	wb.SaveAs(filePath);
//		//	byte[] byteArr = File.ReadAllBytes(filePath).ToArray();
//		//	File.Delete(filePath);
//		//	return byteArr;
//		//}
//		//private async Task<List<UserAllDto>> GetAllData(UserPagingInputDto PagingInputDto, bool v)
//		//{
//		//	var query = userManager.Users.Include(u => u.Department).Include(u => u.Manager).AsQueryable();
//		//	if (PagingInputDto.Filter != null)
//		//	{
//		//		var filter = PagingInputDto.Filter;
//		//		query = query
//		//			.Where(u => u.UserName.Contains(filter) ||
//		//			u.Email.Contains(filter) ||
//		//			u.FullName.Contains(filter) ||
//		//			u.PhoneNumber.Contains(filter));
//		//	}
//		//	if (PagingInputDto.DepartmentId != null)
//		//	{
//		//		query = query.Where(u => u.DepartmentId == PagingInputDto.DepartmentId);
//		//	}
//		//	if (PagingInputDto.PhoneNumber != null)
//		//	{
//		//		query = query.Where(u => u.PhoneNumber.Contains(PagingInputDto.PhoneNumber));
//		//	}
//		//	if (PagingInputDto.Email != null)
//		//	{
//		//		query = query.Where(u => u.Email.ToLower().Contains(PagingInputDto.Email));
//		//	}
//		//	if (PagingInputDto.UserName != null)
//		//	{
//		//		query = query.Where(u => u.UserName.ToLower().Contains(PagingInputDto.UserName));
//		//	}
//		//	var order = query.OrderBy(PagingInputDto.OrderByField + " " + PagingInputDto.OrderType);
//		//	var list = MapperObject.Mapper
//		//		.Map<List<UserAllDto>>(await order.ToListAsync());
//		//	return list;
//		//}
//		//private static DataTable GenerateDatatable(List<UserAllDto> list)
//		//{
//		//	DataTable resultTable = new DataTable();
//		//	using (var reader = ObjectReader.Create(list,
//		//		"Id",
//		//		"UserName",
//		//		"FullName",
//		//		"PhoneNumber",
//		//		"Email",
//		//		"ManagerName",
//		//		"DepartmentName",
//		//		"BranchName",
//		//		"IsSalesman",
//		//		"Status"
//		//		 ))
//		//	{
//		//		resultTable.Load(reader);
//		//		resultTable.Columns["Id"].ColumnName = "Id";
//		//		resultTable.Columns["UserName"].ColumnName = "UserName";
//		//		resultTable.Columns["FullName"].ColumnName = "FullName";
//		//		resultTable.Columns["PhoneNumber"].ColumnName = "PhoneNumber";
//		//		resultTable.Columns["Email"].ColumnName = "Email";
//		//		resultTable.Columns["ManagerName"].ColumnName = "ManagerName";
//		//		resultTable.Columns["DepartmentName"].ColumnName = "DepartmentName";
//		//		resultTable.Columns["BranchName"].ColumnName = "BranchName";
//		//		resultTable.Columns["IsSalesman"].ColumnName = "IsSalesman";
//		//		resultTable.Columns["Status"].ColumnName = "Status";
//		//	}
//		//	return resultTable;
//		//}
//	}
//}
