using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Entitys;
using lxsShop.NewServices.IBaseServices;
using lxsShop.NewServices.Interfaces;

namespace lxsShop.NewServices.Implements
{
 
    public class bannerServer : BaseService<banner>, IbannerServer
    {


        private static readonly IReadOnlyDictionary<string, string> AllowedSortColumns =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["ID"] = "ID",
                ["Img"] = "Img",
                ["URL"] = "URL",
                ["Title"] = "Title",
                ["BackgroundColor"] = "BackgroundColor",
                ["BannerOrder"] = "BannerOrder",
                ["CreateDate"] = "CreateDate"
            };

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="parm"></param>
        /// <returns></returns>
        public async Task<ApiResult<string>> AddAsync(banner parm)
        {
            var res = new ApiResult<string>() { statusCode = 200 };
            try
            {
                var dbres = await Db.Insertable(parm).ExecuteCommandAsync();
                if (dbres == 0)
                {
                    res.statusCode = (int)ApiEnum.Error;
                    res.message = "插入数据失败~";
                }


            }
            catch (Exception ex)
            {
                res.statusCode = (int)ApiEnum.Error;
                res.message = ApiEnum.Error.GetEnumText() + ex.Message;
                // Logger.Default.ProcessError((int)ApiEnum.Error, ex.Message);
            }
            return res;
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="parm"></param>
        /// <returns></returns>
        public async Task<ApiResult<string>> DeleteAsync(string parm)
        {
            var list = Utils.StrToListString(parm);
            var isok = await Db.Deleteable<banner>().Where(m => list.Contains(m.ID.ToString())).ExecuteCommandAsync();


            var res = new ApiResult<string>
            {
                statusCode = isok > 0 ? 200 : 500,
                data = isok > 0 ? "1" : "0",
                message = isok > 0 ? "删除成功~" : "删除失败~"
            };
            return res;
        }


        /// <summary>
        /// 获得列表
        /// </summary>
        /// <returns></returns>
        public async Task<ApiResult<Page<banner>>> GetPagesAsync(PageParm parm)
        {
            var res = new ApiResult<Page<banner>>() { statusCode = (int)ApiEnum.Error };
            try
            {
                
                    var safeOrderBy = SqlOrderByGuard.BuildOrderBy(parm.field, parm.order, AllowedSortColumns);
                    res.data = await Db.Queryable<banner>()
                        .WhereIF(parm.id != 0, g => g.ID == parm.id)
                        .OrderByIF(!string.IsNullOrEmpty(safeOrderBy), safeOrderBy)
                        .ToPageAsync(parm.page, parm.limit);
                

                res.statusCode = (int)ApiEnum.Status;
            }
            catch (System.Exception ex)
            {
                res.message = ex.Message;
            }
            return res;
        }


        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="parm"></param>
        /// <returns></returns>
        public async Task<ApiResult<string>> ModifyAsync(banner parm)
        {
            var res = new ApiResult<string>
            {
                statusCode = (int)ApiEnum.Error
            };

            try
            {
                /*var dbres = await Db.Updateable(parm)
                    .Where(m => m.goodsId == parm.goodsId)
                    .ExecuteCommandAsync();*/

                var dbres = await Db.Updateable(parm)
                    .Where(m => m.ID == parm.ID).ExecuteCommandAsync();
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
                // Logger<>.Default.ProcessError((int)ApiEnum.Error, ex.Message);
            }
            return res;
        }


    }
}
