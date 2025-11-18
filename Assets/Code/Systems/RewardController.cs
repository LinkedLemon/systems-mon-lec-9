using System.Collections.Generic;
using UnityEngine;
using Code.Data;

namespace Code.Systems
{
    public class RewardController
    {
        private List<ItemData> _availableItems;

        public RewardController(List<ItemData> availableItems)
        {
            _availableItems = availableItems;
        }

        public List<ItemData> SelectRandomRewards(int count, List<ItemData> itemPool = null)
        {
            var rewards = new List<ItemData>();

            var sourcePool = itemPool != null && itemPool.Count > 0 ? itemPool : _availableItems;

            if (sourcePool == null || sourcePool.Count == 0)
            {
                Debug.LogWarning("No items available for rewards");
                return rewards;
            }

            var shuffled = new List<ItemData>(sourcePool);

            for (int i = 0; i < Mathf.Min(count, shuffled.Count); i++)
            {
                int randomIndex = Random.Range(i, shuffled.Count);
                var temp = shuffled[i];
                shuffled[i] = shuffled[randomIndex];
                shuffled[randomIndex] = temp;
                rewards.Add(shuffled[i]);
            }

            return rewards;
        }

        public void ApplyItemEffect(ItemData item, RuntimePockyManInstance pockyMan)
        {
            item.ApplyTo(pockyMan);
        }

        public string GetRewardPrompt(List<ItemData> rewards)
        {
            if (rewards == null || rewards.Count == 0)
            {
                return "YOU WON!\nNO REWARDS AVAILABLE.";
            }

            string prompt = "YOU WON!\nCHOOSE YOUR REWARD:\n";
            for (int i = 0; i < rewards.Count; i++)
            {
                if (rewards[i] != null)
                {
                    prompt += $"{i + 1}. {rewards[i].ItemName.ToUpper()} - {rewards[i].Description.ToUpper()}\n";
                }
            }
            return prompt;
        }
    }
}
