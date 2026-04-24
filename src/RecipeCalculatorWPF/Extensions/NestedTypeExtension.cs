using System;
using System.Windows.Markup;
using JetBrains.Annotations;

namespace RecipeCalculator.Extensions
{
	[UsedImplicitly]
	public class NestedTypeExtension : TypeExtension
	{
		public NestedTypeExtension() { }

		public NestedTypeExtension(string typeName) : base(typeName) { }

		public override object? ProvideValue(IServiceProvider serviceProvider)
		{
			string[] types = TypeName.Split('.');
			IXamlTypeResolver resolver = (IXamlTypeResolver) (serviceProvider.GetService(typeof(IXamlTypeResolver)) ??
			                             throw new ApplicationException("Expected non-null result of IXamlTypeResolver type"));
			if (resolver != null && types.Length > 0)
			{
				Type t = resolver.Resolve(types[0]);
				for (int i = 1; i < types.Length; i++)
				{
					var newT = t.GetNestedType(types[i]);
					if (newT == null)
						return null;
					t = newT;
				}
				Type = t;
				return t;
			}
			return null;
		}
	}
}
