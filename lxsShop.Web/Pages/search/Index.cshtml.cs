using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Entitys;
using lxsShop.NewServices;
using lxsShop.NewServices.Interfaces;
using lxsShop.ViewModel;
using lxsShop.Web.Extension;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lxsShop.Web.Pages.search
{
    public class IndexModel : PageModel
    {
        private readonly Isys_configsServer _sysconfigsserver;
        private readonly Igoods_catsServer _goodscatsserver;
        private readonly IgoodServer _goodserver;


        public IndexModel(Igoods_catsServer goodscatsserver, Isys_configsServer sysconfigsserver,
            IgoodServer goodserver)
        {
            _goodscatsserver = goodscatsserver;
            _sysconfigsserver = sysconfigsserver;
            _goodserver = goodserver;
        }


        public List<goods_catsViewModel> goods_cats_top1 { get; set; }
        public List<goods_catsViewModel> goods_cats { get; set; }


        public List<goods_cats> goodscatsLeft { get; set; }




        public List<goodsViewModel> goods { get; set; }

        [BindProperty(SupportsGet = true)] public string keyword { get; set; }
       // [BindProperty(SupportsGet = true)] public int? pages { get; set; }

        public string GoodsCount { get; set; }
        public long TotalPages { get; set; }
        public long CurrentPage { get; set; }


        [FromQuery(Name = "catid")]
        public int CatID { get; set; }

        [FromQuery(Name = "p")]
        public int? pages { get; set; }


        public async Task<IActionResult> OnGetAsync(string keyword)
        {
            keyword = Regex.Replace(keyword ?? string.Empty, @"<[^>]*>", String.Empty);//防止XSS攻击
            this.keyword = keyword;

            if (pages == null || pages < 1) pages = 1;

            ViewData["keywords"] = await _sysconfigsserver.GetKeyAsync("keywords");
            ViewData["description"] = await _sysconfigsserver.GetKeyAsync("description");

            ViewData["Title"] = string.Format("搜索'{0}'相关产品", keyword) + " - " + await _sysconfigsserver.GetKeyAsync("Title");

            var post = await _goodscatsserver.GetPagesAsync(new PageParm() { limit = 20, attr = 0, where = "parentId" });
            goods_cats_top1 = AutoMapperHelper.MapTo<List<goods_catsViewModel>>(post.data.Items);

            var post2 = await _goodscatsserver.GetPagesAsync(new PageParm() { limit = 200 });
            goods_cats = AutoMapperHelper.MapTo<List<goods_catsViewModel>>(post2.data.Items);

            int currentPageInt = Math.Max(1, pages.Value);
            var postgoods = await _goodserver.GetPagesAsync(new PageParm()
            {
                limit = 16, page = currentPageInt, key = keyword, where = "search"
                ,attr = CatID
            });
            var items = postgoods.data?.Items ?? new List<goodsViewModel>();
            goods = AutoMapperHelper.MapTo<List<goodsViewModel>>(items);

            GoodsCount = $"(共{postgoods.data?.TotalItems ?? 0}个产品)";
            TotalPages = postgoods.data?.TotalPages ?? 0;
            CurrentPage = postgoods.data?.CurrentPage ?? currentPageInt;

            //读取搜索找到的类别
            var goodscaID = items.Select(c => c.goodsCatId).Distinct().ToList();
            if (goodscaID.Count > 0)
            {
                var post_getgoodscat = await _goodscatsserver.GetPagesAsync(new PageParm() { limit = 100, IdList = goodscaID, where = "getgoodscat" });
                goodscatsLeft = post_getgoodscat.data?.Items ?? new List<goods_cats>();
            }
            else
            {
                goodscatsLeft = new List<goods_cats>();
            }

            if (IsAjax(HttpContext.Request))
            {
                return Partial("_ProductsList", this);
            }

            return Page();
        }

        public static bool IsAjax(HttpRequest req)
        {
            bool result = false;
            var xreq = req.Headers.ContainsKey("x-requested-with");
            if (xreq)
            {
                result = req.Headers["x-requested-with"] == "XMLHttpRequest";
            }

            return result;
        }




    }
}
