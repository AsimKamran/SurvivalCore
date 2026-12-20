using System;
using System.Collections.Generic;

namespace SurvivalCore.Inventory
{
    [Serializable]
    public sealed class InventorySaveData
    {
        public int capacity;
        public List<StackData> stacks = new List<StackData>();
    }

    [Serializable]
    public struct StackData
    {
        public string id;
        public int count;
    }
}
