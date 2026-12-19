using System;
using System.Collections;
using System.Collections.Generic;
using Entitys;
using lxsShop.ViewModel;
using Microsoft.AspNetCore.Builder;

namespace lxsShop.Web.Extension
{
    /// <summary>
    /// 轻量静态对象映射 Helper（无外部反射依赖）
    /// </summary>
    public static class AutoMapperHelper
    {
        public static void UseStateAutoMapper(this IApplicationBuilder applicationBuilder)
        {
        }

        public static TDestination Map<TDestination>(object source)
        {
            return MapTo<TDestination>(source);
        }

        public static TDestination Map<TSource, TDestination>(TSource source)
        {
            return MapTo<TDestination>(source);
        }

        public static TDestination MapTo<TSource, TDestination>(this TSource source)
        {
            return MapTo<TDestination>(source);
        }

        public static TDestination MapTo<TDestination>(this object source)
        {
            var targetType = typeof(TDestination);
            if (source == null)
            {
                if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    return (TDestination)Activator.CreateInstance(targetType);
                }
                return default;
            }

            if (source is TDestination direct && targetType != typeof(object))
            {
                return direct;
            }

            if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(List<>))
            {
                var itemType = targetType.GetGenericArguments()[0];
                var list = (IList)Activator.CreateInstance(targetType);
                if (source is IEnumerable items)
                {
                    foreach (var item in items)
                    {
                        list.Add(MapSingle(item, itemType));
                    }
                }
                return (TDestination)list;
            }

            return (TDestination)MapSingle(source, targetType);
        }

        private static object MapSingle(object source, Type targetType)
        {
            if (source == null)
            {
                return null;
            }

            if (targetType.IsInstanceOfType(source))
            {
                return source;
            }

            if (source is goods_cats gc && targetType == typeof(goods_catsViewModel))
            {
                return new goods_catsViewModel
                {
                    catId = gc.catId,
                    catName = gc.catName,
                    catNameShort = gc.catNameShort,
                    parentId = gc.parentId ?? 0,
                    catSort = gc.catSort,
                    isShow = gc.isShow
                };
            }

            if (source is article_cats ac && targetType == typeof(article_catsViewModel))
            {
                return new article_catsViewModel
                {
                    catId = ac.catId,
                    catName = ac.catName,
                    CreateDate = ac.CreateDate ?? default
                };
            }

            if (source is articles art && targetType == typeof(articlesViewModel))
            {
                return new articlesViewModel
                {
                    articleId = art.articleId,
                    articleTitle = art.articleTitle,
                    articleContent = art.articleContent,
                    catId = art.catId ?? 0,
                    CreateDate = art.CreateDate
                };
            }

            if (source is brands br && targetType == typeof(brandsViewModel))
            {
                return new brandsViewModel
                {
                    brandId = br.brandId,
                    brandName = br.brandName,
                    brandImg = br.brandImg
                };
            }

            if (source is banner bn && targetType == typeof(bannerViewModel))
            {
                return new bannerViewModel
                {
                    ID = bn.ID,
                    Img = bn.Img,
                    URL = bn.URL,
                    Title = bn.Title,
                    BackgroundColor = bn.BackgroundColor,
                    BannerOrder = bn.BannerOrder ?? 0
                };
            }

            if (source is goods gd && targetType == typeof(goodsViewModel))
            {
                return new goodsViewModel
                {
                    goodsId = gd.goodsId,
                    goodsSn = gd.goodsSn,
                    goodsName = gd.goodsName,
                    goodsImg = gd.goodsImg,
                    isRecom = gd.isRecom != 0,
                    isNew = gd.isNew != 0,
                    brandId = gd.brandId,
                    goodsDesc = gd.goodsDesc,
                    goodsSeoKeywords = gd.goodsSeoKeywords,
                    goodsCatId = gd.goodsCatId,
                    CreateDate = gd.CreateDate,
                    ordering = gd.ordering
                };
            }

            throw new NotSupportedException($"未配置从 {source.GetType().FullName} 到 {targetType.FullName} 的映射。");
        }
    }
}
