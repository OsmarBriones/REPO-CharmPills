using System.Globalization;

namespace CharmPills.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class NumbnessText
	{
		internal static string? Describe(float damageMultiplier)
		{
			return damageMultiplier >= 1f ? null : $"You take {Number((1f - damageMultiplier) * 100f)}% less damage.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
