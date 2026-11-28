using Microsoft.Extensions.Caching.Memory;
using BW_Web_Portal.Pages;

namespace BW_Web_Portal.Data.AccessService
{
    public class CacheService
    {

        private readonly IMemoryCache _memoryCache;
        public CacheService(IMemoryCache memC) 
        { 
            _memoryCache = memC;
        }

        public class DateCount
        {
            public DateTime sDate;
            public DateTime eDate;
            public List<int> myCounts;

            public DateCount(DateTime sDate, DateTime eDate, List<int> myCounts)
            {
                this.sDate = sDate;
                this.eDate = eDate;
                this.myCounts = myCounts;
            }
            public DateCount()
            {

            }
        }

        public List<JobPostings.JPosting> GetSetJobCache(List<JobPostings.JPosting> ticks)
        {
            string key = "_Key_JobPostCache";
            var encodedCache = _memoryCache.Get(key);

            if (encodedCache == null)
            {
                var options = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(DateTime.Now.AddMinutes(60));
                _memoryCache.Set(key, ticks, options);
                return (List<JobPostings.JPosting>) _memoryCache.Get(key);
            }
            else
            {
                return (List<JobPostings.JPosting>) encodedCache;
            }
        }
        public List<JobPostings.JPosting> GetJobCache()
        {
            string key = "_Key_JobPostCache";
            var encodedCache = _memoryCache.Get(key);

            if (encodedCache == null)
            {
                encodedCache = new List<JobPostings.JPosting>();
            }

            return (List<JobPostings.JPosting>)encodedCache;
        }
        public List<JobPostings.JPosting> SetJobCache(List<JobPostings.JPosting> ticks)
        {
            string key = "_Key_JobPostCache";
            var encodedCache = _memoryCache.Get(key);

            if (encodedCache == null)
            {
                var options = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(DateTime.Now.AddMinutes(60));
                _memoryCache.Set(key, ticks, options);
                return (List<JobPostings.JPosting>)_memoryCache.Get(key);
            }
            else
            {
                return (List<JobPostings.JPosting>)encodedCache;
            }
        }

        public DateCount GetDCache()
        {
            string key = "_Key_DateCountCache";
            var encodedCache = _memoryCache.Get(key);

            if (encodedCache == null)
            {
                encodedCache = new DateCount();
            }

            return (DateCount)encodedCache;
        }
        public DateCount SetDCache(DateCount data)
        {
            string key = "_Key_DateCountCache";
            var encodedCache = _memoryCache.Get(key);

            if (encodedCache == null)
            {
                var options = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(DateTime.Now.AddHours(8));
                _memoryCache.Set(key, data, options);
                return (DateCount)_memoryCache.Get(key);
            }
            else
            {
                return (DateCount)encodedCache;
            }
        }
    }
}
