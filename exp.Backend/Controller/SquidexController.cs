using exp.Backend.Helpers;
using exp.Services.Squidex;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Serilog;
using System;
using System.Security.Cryptography;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace exp.Backend.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SquidexController : ControllerBase
    {
        private readonly ISquidexService _squidexService;
        private readonly IMemoryCache _memoryCache;

        public SquidexController(ISquidexService squidexService, IMemoryCache memoryCache)
        {
            _squidexService = squidexService;
            _memoryCache = memoryCache;
        }
        [HttpPost("postGraphQLAsync")]
        //public async Task<IActionResult> PostGraphQLAsync(string query)
        //{
        //    var result = await _squidexService.PostGraphQLAsync(query);

        //    return Ok(result);
        //}
        public async Task<IActionResult> PostGraphQLAsync([FromBody] string query)
        {
            var cacheKey = GetCacheKey(query);
            try
            {
                var result = await _squidexService.PostGraphQLAsync(query);
                var dateExist = _memoryCache.TryGetValue("nextUpdateCache", out DateTime cachedResult);
                var queryExistInCache = _memoryCache.TryGetValue(cacheKey, out object value);
                if ((dateExist && cachedResult <= DateTime.Now) || !dateExist || !queryExistInCache)
                {
                    var nextUpdateCache = DateTime.Now.AddMinutes(2);
                    _memoryCache.Set(cacheKey, result);
                    _memoryCache.Set("nextUpdateCache", nextUpdateCache);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                if (_memoryCache.TryGetValue(cacheKey, out object cachedResult))
                {
                    return Ok(cachedResult);
                }

                throw new Exception(ex.InnerException.Message);
            }
        }
        private string GetCacheKey(string query)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(query));
            return "graphql_" + Convert.ToBase64String(hash);
        }
        [HttpGet("getAsset")]
        public async Task<IActionResult> GetAsset(string assetCode)
        {
            var cacheKey = GetCacheKey(assetCode);

            try
            {
                var (content, contentType) = await _squidexService.GetAsset(assetCode);
                var dateExist = _memoryCache.TryGetValue("nextUpdateCache", out DateTime cachedResult);
                var queryExistInCache = _memoryCache.TryGetValue(cacheKey, out object value);
                if ((dateExist && cachedResult <= DateTime.Now) || !dateExist || !queryExistInCache)
                {
                    var nextUpdateCache = DateTime.Now.AddMinutes(2);
                    var cachedAsset = new CachedAsset
                    {
                        Content = content,
                        ContentType = contentType
                    };
                    _memoryCache.Set(cacheKey, cachedAsset);
                    _memoryCache.Set("nextUpdateCache", nextUpdateCache);
                }

                return File(content, contentType);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                if (_memoryCache.TryGetValue(cacheKey, out CachedAsset cachedResult))
                {
                    return File(cachedResult.Content, cachedResult.ContentType);
                }

                throw new Exception(ex.InnerException.Message);
            }
        }

    }
}
