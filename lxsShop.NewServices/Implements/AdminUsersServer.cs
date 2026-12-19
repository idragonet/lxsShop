using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Entitys;
using lxsShop.NewServices.IBaseServices;
using lxsShop.NewServices.Interfaces;
using Masuit.Tools.Security;
using Microsoft.Extensions.Logging;
using SqlSugar;

namespace lxsShop.NewServices.Implements
{


    public class AdminUsersServer : BaseService<AdminUsers>, IAdminUsersServer
    {
        #region  用户登录和授权菜单查询
        /// <summary>
        /// 用户登录实现
        /// </summary>
        /// <param name="parm"></param>
        /// <returns></returns>
        public async Task<ApiResult<AdminUsers>> LoginAsync(AdminUsers parm,string IP)

        {
            var res = new ApiResult<AdminUsers>() { statusCode = (int)ApiEnum.Error };
            try
            {
                if (parm == null || string.IsNullOrWhiteSpace(parm.loginName) || string.IsNullOrEmpty(parm.loginPwd))
                {
                    res.message = "用户名或密码不能为空";
                    return res;
                }

                var model = await Db.Queryable<AdminUsers>()
                        .Where(m => m.loginName == parm.loginName).FirstAsync();

                //一个IP 5分钟用户名密码错误10次，拒绝登录
                var dt = DateTime.Now.AddMinutes(-5);
                var fail = await Db.Queryable<log_logins>().Where(c => c.loginIp == IP && c.loginTime > dt).CountAsync();
                if (fail >= 10)
                {
                    res.message = "服务器忙~";
                    return res;
                }

                if (model == null)
                {
                    await log_loginsDb.InsertAsync(new log_logins { LoginUser = parm.loginName, PASSWord = "***", loginIp = IP, loginTime = DateTime.Now });

                    res.message = "账号或密码错误";
                    return res;
                }

                if (!string.Equals(model.loginPwd, parm.loginPwd.MDString(), StringComparison.OrdinalIgnoreCase))// MD5加密
                {
                    await log_loginsDb.InsertAsync(new log_logins { LoginUser = parm.loginName, PASSWord = "***", loginIp = IP, loginTime = DateTime.Now });

                    res.message = "账号或密码错误~";
                    return res;
                }

                //修改登录时间
                model.LastLoginTime = DateTime.Now;
                await AdminUsersDb.UpdateAsync(model);



                res.statusCode = (int)ApiEnum.Status;
                res.data = model;
            }
            catch (Exception ex)
            {
                res.message = ex.Message;
                // Logger<>.Default.ProcessError((int)ApiEnum.Error, ex.Message);
            }
            return res;
        }
  
        #endregion

        /// <summary>
        /// 添加部门信息
        /// </summary>
        /// <param name="parm"></param>
        /// <returns></returns>
        public async Task<ApiResult<string>> AddAsync(AdminUsers parm)

        {
            throw new NotImplementedException();
        }

     

        /// <summary>
        /// 删除部门
        /// </summary>
        /// <param name="parm"></param>
        /// <returns></returns>
        public async Task<ApiResult<string>> DeleteAsync(string parm)
        {
            var list = Utils.StrToListString(parm);
            var isok = await Db.Deleteable<AdminUsers>().Where(m => list.Contains(m.ID.ToString())).ExecuteCommandAsync();
           
            var res = new ApiResult<string>
            {
                statusCode = isok > 0 ? 200 : 500,
                data = isok > 0 ? "1" : "0",
                message = isok > 0 ? "删除成功~" : "删除失败~"
            };
            return res;
        }

        public async Task<ApiResult<string>> ModifyAsync(AdminUsers parm,string NewPwd)
        {
            var res = new ApiResult<string>
            {
                statusCode = (int)ApiEnum.Error
            };

            try
            {
                if (parm == null || string.IsNullOrWhiteSpace(parm.loginName) || string.IsNullOrEmpty(parm.loginPwd) || string.IsNullOrEmpty(NewPwd))
                {
                    res.message = "参数无效~";
                    res.statusCode = (int)ApiEnum.ParameterError;
                    return res;
                }

                var existingUser = await Db.Queryable<AdminUsers>().FirstAsync(m => m.loginName == parm.loginName);
                if (existingUser == null || !string.Equals(existingUser.loginPwd, parm.loginPwd.MDString(), StringComparison.OrdinalIgnoreCase))
                {
                    res.message = "旧密码错误~";
                    res.statusCode = (int)ApiEnum.ParameterError;
                    return res;
                }

                var newHash = NewPwd.MDString();
                var dbres = await Db.Updateable<AdminUsers>().SetColumns(m => new AdminUsers()
                {
                    loginPwd = newHash
                }).Where(m => m.ID == existingUser.ID).ExecuteCommandAsync();
                if (dbres > 0)
                {
                    res.statusCode = (int)ApiEnum.Status;
                    res.message = "更新成功！";
                }
                else
                {
                    res.message = "更新失败！";
                }

            }
            catch (Exception ex)
            {
                res.message = ApiEnum.Error.GetEnumText() + ex.Message;
                
            }
            return res;
        }


      
       

        /// <summary>
        /// 获得列表
        /// </summary>
        /// <returns></returns>
        async Task<ApiResult<Page<AdminUsers>>> IAdminUsersServer.GetPagesAsync(PageParm parm)
        {
            var res = new ApiResult<Page<AdminUsers>>();
            try
            {
                var adminGuidList = new List<string>();
                //判断是否根据角色查询用户信息
                /*if (!string.IsNullOrEmpty(parm.guid))
                {
                    adminGuidList = await Db.Queryable<SysPermissions>()
                        .Where(m => m.RoleGuid == parm.guid && m.Types == 2)
                        .Select(m => m.AdminGuid).ToListAsync();
                }*/
                //查询角色
              
                res.data = await Db.Queryable<AdminUsers>()
                         .WhereIF(!string.IsNullOrEmpty(parm.key), m => m.loginName== parm.key)
                      //  .WhereIF(!string.IsNullOrEmpty(parm.guid), m => adminGuidList.Contains(m.Guid))
                        .OrderBy(m => m.CreateDate).ToPageAsync(parm.page, parm.limit);
                
            }
            catch (Exception ex)
            {
                res.message = ApiEnum.Error.GetEnumText() + ex.Message;
                res.statusCode = (int)ApiEnum.Error;
               // Logger<>.Default.ProcessError((int)ApiEnum.Error, ex.Message);
            }
            return res;
        }

      
    }
}
