using System;
using Unity.VisualScripting;

[Serializable]
public class PlayerAchievement
{
    public JsonGuid achievementGuid;

    public bool acquired;

    
    public JsonDateTime date;
}
[Serializable]
public struct JsonDateTime
{
    public long timeCode;

    public static implicit operator DateTime(JsonDateTime jdt)
    {
        return DateTime.FromFileTimeUtc(jdt.timeCode);
    }

    public static implicit operator JsonDateTime(DateTime dt)
    {
        JsonDateTime jdt = new JsonDateTime();
        jdt.timeCode = dt.ToFileTimeUtc();
        return jdt;
    }
}
[Serializable]
public struct JsonGuid
{
    public string serialized;

    public static implicit operator Guid(JsonGuid jguid)
    {
        return new Guid(jguid.serialized);
    }

    public static implicit operator JsonGuid(Guid guid)
    {
        JsonGuid jguid = new JsonGuid();
        jguid.serialized = guid.ToSafeString();
        return jguid;
    }
}
