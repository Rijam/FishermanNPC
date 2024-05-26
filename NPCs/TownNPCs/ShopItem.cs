using System.Collections.Generic;
using Terraria;

namespace FishermanNPC.NPCs.TownNPCs
{
	public class ShopItem(int itemType, int price, List<Condition> condition)
	{
		public int ItemType { get; set; } = itemType;
		public int Price { get; set; } = price;
		public List<Condition> Condition { get; set; } = condition;
	}
}