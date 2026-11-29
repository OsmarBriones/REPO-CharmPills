using CharmPills.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmPills.Tests
{
	[TestClass]
	public class NumbnessTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"You take 50% less damage.",
				NumbnessText.Describe(0.5f));
		}

		[TestMethod]
		public void Describe_UsesTheSettingsInForce2()
		{
			Assert.AreEqual(
				"You take 90% less damage.",
				NumbnessText.Describe(0.1f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(NumbnessText.Describe(1f));
		}
	}
}
