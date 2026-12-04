using Microsoft.Extensions.Caching.Memory;

namespace MuangThai.Web.Utilities;

/// <summary>แคชอายุสั้นสำหรับผลที่ได้จากการเรียก MTI ภายนอกซึ่งช้า (หลายวินาที) และเปลี่ยนไม่บ่อย — ไม่แคชผลที่ล้มเหลว</summary>
public static class ShortCache
{
    private static readonly MemoryCache Store = new(new MemoryCacheOptions { SizeLimit = 500 });

    public static T GetOrAdd<T>(string key, TimeSpan ttl, Func<T> factory, Func<T, bool>? cacheable = null, TimeSpan? failTtl = null)
    {
        if (Store.TryGetValue(key, out T? hit) && hit != null) return hit;
        var value = factory();
        if (value != null)
        {
            // ผลล้มเหลวแคชแบบสั้นมาก (ถ้ากำหนด failTtl) เพื่อไม่ให้ทุกคำขอต้องรอ timeout ของระบบปลายทางซ้ำ ๆ
            var ok = cacheable?.Invoke(value) ?? true;
            if (ok || failTtl != null)
                Store.Set(key, value, new MemoryCacheEntryOptions { Size = 1, AbsoluteExpirationRelativeToNow = ok ? ttl : failTtl });
        }
        return value;
    }
}
