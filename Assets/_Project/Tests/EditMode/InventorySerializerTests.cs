using System;
using NUnit.Framework;
using SurvivalCore.Inventory;

namespace SurvivalCore.Tests
{
    public class InventorySerializerTests
    {
        private ItemDefinition _wood;
        private ItemDefinition _sword;

        private ItemDefinition Resolve(string id) =>
            id == "wood" ? _wood : id == "sword" ? _sword : null;

        [SetUp]
        public void SetUp()
        {
            _wood = new ItemDefinition("wood", 10);
            _sword = new ItemDefinition("sword");
        }

        [Test]
        public void RoundTrip_PreservesCountsAndCapacity()
        {
            var original = new Inventory.Inventory(4);
            original.Add(_wood, 17);
            original.Add(_sword, 1);

            var restored = InventorySerializer.FromJson(InventorySerializer.ToJson(original), Resolve);

            Assert.AreEqual(4, restored.Capacity);
            Assert.AreEqual(17, restored.CountOf("wood"));
            Assert.AreEqual(1, restored.CountOf("sword"));
        }

        [Test]
        public void RoundTrip_EmptyInventory()
        {
            var restored = InventorySerializer.FromJson(
                InventorySerializer.ToJson(new Inventory.Inventory(3)), Resolve);
            Assert.AreEqual(3, restored.Capacity);
            Assert.AreEqual(0, restored.CountOf("wood"));
        }

        [Test]
        public void FromJson_UnknownItem_Throws()
        {
            var inv = new Inventory.Inventory(2);
            inv.Add(_wood, 1);
            string json = InventorySerializer.ToJson(inv);

            Assert.Throws<InvalidOperationException>(() => InventorySerializer.FromJson(json, _ => null));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void FromJson_Blank_Throws(string json)
        {
            Assert.Throws<ArgumentException>(() => InventorySerializer.FromJson(json, Resolve));
        }

        [Test]
        public void FromJson_ExceedsCapacity_Throws()
        {
            const string json = "{\"capacity\":1,\"stacks\":[{\"id\":\"wood\",\"count\":10},{\"id\":\"wood\",\"count\":5}]}";
            Assert.Throws<InvalidOperationException>(() => InventorySerializer.FromJson(json, Resolve));
        }

        [Test]
        public void FromJson_ZeroCapacity_Throws()
        {
            Assert.Throws<FormatException>(() => InventorySerializer.FromJson("{\"capacity\":0}", Resolve));
        }
    }
}
