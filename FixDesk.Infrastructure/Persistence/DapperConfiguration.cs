using System.Data;
using System.Globalization;
using Dapper;
using FixDesk.Domain.Abstractions;

namespace FixDesk.Infrastructure.Persistence
{
    // SQLite stores values with EF Core's converters: Guid as TEXT, DateTime as UTC ticks,
    // bool/enum as INTEGER. These handlers let Dapper map a row straight to a DTO record.
    public static class DapperConfiguration
    {
        public static void Register()
        {
            SqlMapper.AddTypeHandler(new GuidHandler());
            SqlMapper.AddTypeHandler(new UtcDateTimeHandler());
            SqlMapper.AddTypeHandler(new BoolHandler());
            SqlMapper.AddTypeHandler(new Int32Handler());

            // Every domain enum is stored as its INTEGER value. Registering the handler also
            // registers the Nullable<T> variant, which the ticket DTOs use.
            foreach (var enumType in typeof(Entity<>).Assembly.GetTypes().Where(t => t.IsEnum))
            {
                var handlerType = typeof(EnumHandler<>).MakeGenericType(enumType);
                SqlMapper.AddTypeHandler(enumType, (SqlMapper.ITypeHandler)Activator.CreateInstance(handlerType)!);
            }
        }

        private sealed class GuidHandler : SqlMapper.TypeHandler<Guid>
        {
            public override Guid Parse(object value) => value switch
            {
                Guid guid => guid,
                string text => Guid.Parse(text),
                _ => throw new InvalidOperationException($"Cannot convert '{value.GetType()}' to Guid.")
            };

            public override void SetValue(IDbDataParameter parameter, Guid value)
                => parameter.Value = value.ToString();
        }

        private sealed class UtcDateTimeHandler : SqlMapper.TypeHandler<DateTime>
        {
            public override DateTime Parse(object value)
                => new(Convert.ToInt64(value, CultureInfo.InvariantCulture), DateTimeKind.Utc);

            public override void SetValue(IDbDataParameter parameter, DateTime value)
                => parameter.Value = value.ToUniversalTime().Ticks;
        }

        private sealed class BoolHandler : SqlMapper.TypeHandler<bool>
        {
            public override bool Parse(object value)
                => Convert.ToInt64(value, CultureInfo.InvariantCulture) != 0L;

            public override void SetValue(IDbDataParameter parameter, bool value)
                => parameter.Value = value ? 1L : 0L;
        }

        private sealed class Int32Handler : SqlMapper.TypeHandler<int>
        {
            public override int Parse(object value)
                => Convert.ToInt32(value, CultureInfo.InvariantCulture);

            public override void SetValue(IDbDataParameter parameter, int value)
                => parameter.Value = value;
        }

        private sealed class EnumHandler<TEnum> : SqlMapper.TypeHandler<TEnum>
            where TEnum : struct, Enum
        {
            public override TEnum Parse(object value)
                => (TEnum)Enum.ToObject(typeof(TEnum), Convert.ToInt64(value, CultureInfo.InvariantCulture));

            public override void SetValue(IDbDataParameter parameter, TEnum value)
                => parameter.Value = Convert.ToInt64(value, CultureInfo.InvariantCulture);
        }
    }
}
