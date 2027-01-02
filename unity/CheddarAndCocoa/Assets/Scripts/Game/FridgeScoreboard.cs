using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CheddarAndCocoa.Game
{
    /// <summary>
    /// Persistent "fridge" board for family bests - stars and scores per mission plus a Family Night
    /// aggregate. JSON under persistentDataPath so the next couch night can trash-talk last week's
    /// Kitchen clear without needing Adventure Map unlocks.
    /// </summary>
    [Serializable]
    public sealed class FridgeMissionBest
    {
        public string MissionId;
        public int BestScore;
        public int BestStars;
        public string BestRank = string.Empty;
        public int Clears;
        public int Attempts;
    }

    [Serializable]
    public sealed class FridgeSnapshot
    {
        public int Version = 1;
        public int FamilyNightBestStars;
        public int FamilyNightBestScore;
        public int FamilyNightClears;
        public List<FridgeMissionBest> Missions = new List<FridgeMissionBest>();
    }

    public sealed class FridgeScoreboard
    {
        public const int CurrentVersion = 1;
        public const string SaveFileName = "family-fridge-scoreboard.json";

        private readonly string _savePath;
        private FridgeSnapshot _snapshot;

        public FridgeSnapshot Snapshot => _snapshot;
        public string SavePath => _savePath;

        private FridgeScoreboard(string savePath, FridgeSnapshot snapshot)
        {
            _savePath = savePath ?? string.Empty;
            _snapshot = snapshot ?? new FridgeSnapshot();
            if (_snapshot.Missions == null) _snapshot.Missions = new List<FridgeMissionBest>();
            _snapshot.Version = CurrentVersion;
        }

        public static string DefaultSavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static FridgeScoreboard LoadDefault() => Load(DefaultSavePath);

        public static FridgeScoreboard Load(string savePath)
        {
            FridgeSnapshot snapshot = null;
            if (!string.IsNullOrEmpty(savePath) && File.Exists(savePath))
            {
                try
                {
                    string json = File.ReadAllText(savePath);
                    if (!string.IsNullOrWhiteSpace(json))
                        snapshot = JsonUtility.FromJson<FridgeSnapshot>(json);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"Fridge scoreboard could not be read. Starting fresh. {ex.Message}");
                }
            }

            return new FridgeScoreboard(savePath, snapshot ?? new FridgeSnapshot());
        }

        public static FridgeScoreboard CreateInMemoryForTests() =>
            new FridgeScoreboard(string.Empty, new FridgeSnapshot());

        public bool Save()
        {
            if (string.IsNullOrEmpty(_savePath)) return false;
            try
            {
                string directory = Path.GetDirectoryName(_savePath);
                if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                File.WriteAllText(_savePath, JsonUtility.ToJson(_snapshot, true));
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Fridge scoreboard save failed. {ex.Message}");
                return false;
            }
        }

        public void Clear()
        {
            _snapshot = new FridgeSnapshot();
            if (!string.IsNullOrEmpty(_savePath) && File.Exists(_savePath)) File.Delete(_savePath);
        }

        public bool TryGetMissionBest(GameManager.MissionVariant mission, out FridgeMissionBest best)
        {
            best = Find(mission.ToString());
            return best != null;
        }

        public int BestScore(GameManager.MissionVariant mission) =>
            TryGetMissionBest(mission, out var best) ? best.BestScore : 0;

        public int BestStars(GameManager.MissionVariant mission) =>
            TryGetMissionBest(mission, out var best) ? best.BestStars : 0;

        /// <summary>
        /// Records a mission result. Returns true when this run set a new fridge best (score or stars).
        /// </summary>
        public bool RecordMissionResult(GameManager.MissionVariant mission, int score, int stars, string rank, bool cleared)
        {
            string id = mission.ToString();
            FridgeMissionBest record = GetOrCreate(id);
            record.Attempts++;
            if (cleared) record.Clears++;

            int clampedStars = Mathf.Clamp(stars, 0, 3);
            bool newRecord = false;
            if (score > record.BestScore)
            {
                record.BestScore = score;
                newRecord = true;
            }
            if (clampedStars > record.BestStars)
            {
                record.BestStars = clampedStars;
                newRecord = true;
            }
            if (!string.IsNullOrEmpty(rank) && (newRecord || string.IsNullOrEmpty(record.BestRank)))
                record.BestRank = rank;

            Save();
            return newRecord;
        }

        /// <summary>
        /// Family Night aggregate: sum of stars/scores across the five playlist clears in one sitting.
        /// </summary>
        public bool RecordFamilyNightComplete(int totalStars, int totalScore)
        {
            _snapshot.FamilyNightClears++;
            bool newRecord = false;
            if (totalStars > _snapshot.FamilyNightBestStars)
            {
                _snapshot.FamilyNightBestStars = totalStars;
                newRecord = true;
            }
            if (totalScore > _snapshot.FamilyNightBestScore)
            {
                _snapshot.FamilyNightBestScore = totalScore;
                newRecord = true;
            }
            Save();
            return newRecord;
        }

        public string HomeSummaryLine()
        {
            int clears = 0;
            int stars = 0;
            for (int i = 0; i < _snapshot.Missions.Count; i++)
            {
                clears += _snapshot.Missions[i].Clears;
                stars += _snapshot.Missions[i].BestStars;
            }

            if (clears == 0 && _snapshot.FamilyNightClears == 0)
                return "Fridge is empty - first Family Night pins the magnets.";

            return $"Fridge: {stars}★ bests  •  {_snapshot.FamilyNightClears} Family Nights  •  " +
                   $"FN best {_snapshot.FamilyNightBestStars}★ / {_snapshot.FamilyNightBestScore}";
        }

        public string MissionFridgeLabel(GameManager.MissionVariant mission)
        {
            if (!TryGetMissionBest(mission, out var best) || best.Clears <= 0)
                return "Fridge: —";
            return $"Fridge: {best.BestStars}★  best {best.BestScore}" +
                   (string.IsNullOrEmpty(best.BestRank) ? string.Empty : $"  ({best.BestRank})");
        }

        private FridgeMissionBest GetOrCreate(string missionId)
        {
            FridgeMissionBest existing = Find(missionId);
            if (existing != null) return existing;
            var created = new FridgeMissionBest { MissionId = missionId };
            _snapshot.Missions.Add(created);
            return created;
        }

        private FridgeMissionBest Find(string missionId)
        {
            for (int i = 0; i < _snapshot.Missions.Count; i++)
                if (_snapshot.Missions[i] != null && _snapshot.Missions[i].MissionId == missionId)
                    return _snapshot.Missions[i];
            return null;
        }
    }
}
