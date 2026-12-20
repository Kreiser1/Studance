namespace Studance.Data
{
	using System;
	using System.Collections.Frozen;
	using System.Collections.Generic;
	using System.Linq.Expressions;
	using System.Reflection;

	internal static class TypeConstructor<T> where T : class, new()
	{
		public static FrozenDictionary<string, Func<T, object?>> Getters { get; } = CreateGetters().ToFrozenDictionary();
		public static FrozenDictionary<string, Action<T, object?>> Setters { get; } = CreateSetters().ToFrozenDictionary();
		public static Func<T> New { get; } = Expression.Lambda<Func<T>>(Expression.New(typeof(T))).Compile();

		private static Dictionary<string, Func<T, object?>> CreateGetters()
		{
			Dictionary<string, Func<T, object?>> getters = [];

			foreach (PropertyInfo property in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
			{
				if (!property.CanRead || property.GetIndexParameters().Length > 0)
					continue;

				ParameterExpression instance = Expression.Parameter(typeof(T), "instance");

				getters[property.Name] = Expression.Lambda<Func<T, object?>>(
					Expression.Convert(Expression.Property(instance, property), typeof(object)),
					instance
				).Compile();
			}

			return getters;
		}

		private static Dictionary<string, Action<T, object?>> CreateSetters()
		{
			Dictionary<string, Action<T, object?>> setters = [];

			foreach (PropertyInfo property in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
			{
				if (!property.CanWrite || property.GetIndexParameters().Length > 0)
					continue;

				ParameterExpression instance = Expression.Parameter(typeof(T), "instance");
				ParameterExpression value = Expression.Parameter(typeof(object), "value");

				setters[property.Name] = Expression.Lambda<Action<T, object?>>(
					Expression.Assign(
						Expression.Property(instance, property),
						Expression.Convert(value, property.PropertyType)
					),
					instance,
					value
				).Compile();
			}

			return setters;
		}
	}
}
