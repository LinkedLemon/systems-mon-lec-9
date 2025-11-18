using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Code.Data;

namespace Code.Editor
{
    public static class CSVImporter
    {
        private const string PockyManOutputPath = "Assets/Resources/PockyMon";
        private const string ItemsOutputPath = "Assets/Resources/Items";
        private const string TypeChartOutputPath = "Assets/Resources";

        [MenuItem("PockyMan/Import CSV Data")]
        public static void ImportAllCSVData()
        {
            ImportPockyManRoster();
            ImportItems();
            ImportTypeChart();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("CSV Import Complete!");
        }

        private static void ImportPockyManRoster()
        {
            TextAsset csvFile = Resources.Load<TextAsset>("Spreadsheets/pockyman_roster");
            if (csvFile == null)
            {
                Debug.LogError("Could not load pockyman_roster.csv");
                return;
            }

            if (!Directory.Exists(PockyManOutputPath))
            {
                Directory.CreateDirectory(PockyManOutputPath);
            }

            string[] lines = csvFile.text.Split('\n');
            int importedCount = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] values = lines[i].Split(',');
                if (values.Length < 13) continue;

                try
                {
                    string name = values[0].Trim();
                    int hp = int.Parse(values[1].Trim());
                    int defense = int.Parse(values[2].Trim());
                    int speed = int.Parse(values[3].Trim());
                    PockyManType type = (PockyManType)Enum.Parse(typeof(PockyManType), values[4].Trim());
                    bool isPlayerOption = bool.Parse(values[5].Trim());
                    string description = values[6].Trim();

                    string attack1Name = values[7].Trim();
                    int attack1Power = int.Parse(values[8].Trim());
                    int attack1Accuracy = int.Parse(values[9].Trim());
                    string attack2Name = values[10].Trim();
                    int attack2Power = int.Parse(values[11].Trim());
                    int attack2Accuracy = int.Parse(values[12].Trim());

                    string assetPath = $"{PockyManOutputPath}/{name}.asset";
                    PockyManData asset = AssetDatabase.LoadAssetAtPath<PockyManData>(assetPath);

                    if (asset == null)
                    {
                        asset = ScriptableObject.CreateInstance<PockyManData>();
                        AssetDatabase.CreateAsset(asset, assetPath);
                    }

                    asset.PockyManName = name;
                    asset.MaxHP = hp;
                    asset.CurrentHP = hp;
                    asset.Defense = defense;
                    asset.Speed = speed;
                    asset.Type = type;
                    asset.IsPlayerOption = isPlayerOption;
                    asset.Description = description;

                    asset.Attack1 = new AttackData { AttackName = attack1Name, BasePower = attack1Power, Accuracy = attack1Accuracy };
                    asset.Attack2 = new AttackData { AttackName = attack2Name, BasePower = attack2Power, Accuracy = attack2Accuracy };

                    EditorUtility.SetDirty(asset);
                    importedCount++;
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error parsing pockyman_roster.csv line {i + 1}: {e.Message}");
                }
            }

            Debug.Log($"Imported {importedCount} PockyMon");
        }

        private static void ImportItems()
        {
            TextAsset csvFile = Resources.Load<TextAsset>("Spreadsheets/items");
            if (csvFile == null)
            {
                Debug.LogError("Could not load items.csv");
                return;
            }

            if (!Directory.Exists(ItemsOutputPath))
            {
                Directory.CreateDirectory(ItemsOutputPath);
            }

            string[] lines = csvFile.text.Split('\n');
            int importedCount = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] values = lines[i].Split(',');
                if (values.Length < 5) continue;

                try
                {
                    int id = int.Parse(values[0].Trim());
                    string name = values[1].Trim();
                    EffectType effectType = (EffectType)Enum.Parse(typeof(EffectType), values[2].Trim());
                    int effectValue = int.Parse(values[3].Trim());
                    string description = values[4].Trim();

                    ItemData asset = ScriptableObject.CreateInstance<ItemData>();
                    asset.ItemID = id;
                    asset.ItemName = name;
                    asset.EffectType = effectType;
                    asset.EffectValue = effectValue;
                    asset.Description = description;

                    string assetPath = $"{ItemsOutputPath}/{name}.asset";
                    AssetDatabase.CreateAsset(asset, assetPath);
                    importedCount++;
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error parsing items.csv line {i + 1}: {e.Message}");
                }
            }

            Debug.Log($"Imported {importedCount} Items");
        }

        private static void ImportTypeChart()
        {
            TextAsset csvFile = Resources.Load<TextAsset>("Spreadsheets/type_chart");
            if (csvFile == null)
            {
                Debug.LogError("Could not load type_chart.csv");
                return;
            }

            string[] lines = csvFile.text.Split('\n');
            if (lines.Length < 2) return;

            TypeChartData asset = ScriptableObject.CreateInstance<TypeChartData>();
            asset.Multipliers = new System.Collections.Generic.Dictionary<PockyManType, System.Collections.Generic.Dictionary<PockyManType, float>>();

            string[] headers = lines[0].Split(',');
            PockyManType[] defenderTypes = new PockyManType[headers.Length - 1];

            for (int i = 1; i < headers.Length; i++)
            {
                defenderTypes[i - 1] = (PockyManType)Enum.Parse(typeof(PockyManType), headers[i].Trim());
            }

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] values = lines[i].Split(',');
                if (values.Length < 2) continue;

                try
                {
                    PockyManType attackerType = (PockyManType)Enum.Parse(typeof(PockyManType), values[0].Trim());

                    for (int j = 1; j < values.Length && j - 1 < defenderTypes.Length; j++)
                    {
                        float multiplier = float.Parse(values[j].Trim());
                        asset.SetMultiplier(attackerType, defenderTypes[j - 1], multiplier);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error parsing type_chart.csv line {i + 1}: {e.Message}");
                }
            }

            string assetPath = $"{TypeChartOutputPath}/TypeChart.asset";
            AssetDatabase.CreateAsset(asset, assetPath);
            Debug.Log("Imported Type Chart");
        }
    }
}
