using System;
using UnityEngine;

namespace SurvivalCore.Inventory
{
    /// <summary>JSON persistence for Inventory. Item definitions are resolved by id on load.</summary>
    public static class InventorySerializer
    {
        public static string ToJson(Inventory inventory)
        {
            if (inventory == null) throw new ArgumentNullException(nameof(inventory));

            var data = new InventorySaveData { capacity = inventory.Capacity };
            foreach (var stack in inventory.GetStacks())
                data.stacks.Add(new StackData { id = stack.Key, count = stack.Value });

            return JsonUtility.ToJson(data);
        }

        public static Inventory FromJson(string json, Func<string, ItemDefinition> resolve)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new ArgumentException("Save data is empty.", nameof(json));
            if (resolve == null) throw new ArgumentNullException(nameof(resolve));

            var data = JsonUtility.FromJson<InventorySaveData>(json);
            if (data == null || data.capacity <= 0) throw new FormatException("Invalid inventory save data.");

            var inventory = new Inventory(data.capacity);
            foreach (var stack in data.stacks)
            {
                var item = resolve(stack.id)
                    ?? throw new InvalidOperationException($"Unknown item id '{stack.id}'.");
                if (inventory.Add(item, stack.count) != 0)
                    throw new InvalidOperationException("Save data exceeds inventory capacity.");
            }
            return inventory;
        }
    }
}
