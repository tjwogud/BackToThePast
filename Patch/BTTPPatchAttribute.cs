using HarmonyLib;
using System;
using System.Runtime.CompilerServices;

namespace BackToThePast.Patch
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class BTTPPatchAttribute : HarmonyPatch
	{
		public BTTPPatchAttribute() : base() { }

		public BTTPPatchAttribute(Type declaringType, string methodName, Type[] argumentTypes = null, [CallerMemberName] string typeName = null) : base(declaringType, methodName, argumentTypes)
		{
			if (AccessTools.Method(declaringType, methodName, argumentTypes) != null)
				return;
			Main.Logger.Error($"No method! ({typeName}.cs)");
		}
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class IgnoreSettingAttribute : Attribute
    {
    }
}
