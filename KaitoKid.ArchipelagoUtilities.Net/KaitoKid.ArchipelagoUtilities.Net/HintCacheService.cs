using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using KaitoKid.ArchipelagoUtilities.Net.Client;
using KaitoKid.Utilities.Interfaces;
using System;
using System.Linq;

namespace KaitoKid.ArchipelagoUtilities.Net
{
    public static class HintCacheService
    {
        private static ILogger _logger;
        private static ArchipelagoClient _archipelago;
        private static string _myName;
        private static Hint[] _allHints;
        private static Hint[] _myActiveHints;
        private static Hint[] _myActiveDesiredHints;
        private static Hint[] _myActiveAvoidedHints;
        private static int _gameTimeLastRefreshedHints;
        private static DateTime _realTimeLastRefreshedHints;
        private static int _minutesBeforeRefreshHints = 10;

        public static void Initialize(ILogger logger, ArchipelagoClient archipelago)
        {
            _logger = logger;
            _archipelago = archipelago;
            _myName = _archipelago.GetPlayerName();
            _gameTimeLastRefreshedHints = -1; // The default parameter is 0, which means it will get refreshed the first time someone uses it
        }

        public static void SetMinutesBeforeRefresh(int minutesBeforeRefresh)
        {
            _minutesBeforeRefreshHints = minutesBeforeRefresh;
        }

        public static Hint[] GetMyActiveHints(int timeId = 0)
        {
            if (ShouldRefreshHints(timeId))
            {
                RefreshHints(timeId);
            }

            return _myActiveHints;
        }

        public static Hint[] GetMyActiveDesiredHints(int timeId = 0)
        {
            if (ShouldRefreshHints(timeId))
            {
                RefreshHints(timeId);
            }

            return _myActiveDesiredHints;
        }

        public static Hint[] GetMyActiveAvoidedHints(int timeId = 0)
        {
            if (ShouldRefreshHints(timeId))
            {
                RefreshHints(timeId);
            }

            return _myActiveAvoidedHints;
        }

        private static bool ShouldRefreshHints(int timeId)
        {
            return timeId != _gameTimeLastRefreshedHints || (DateTime.Now - _realTimeLastRefreshedHints).TotalMinutes >= _minutesBeforeRefreshHints;
        }

        private static void RefreshHints(int timeId = 0)
        {
            _allHints = _archipelago.GetHints();
            _myActiveHints = FilterToActiveHints(_allHints);
            _myActiveDesiredHints = FilterToActiveDesiredHints(_myActiveHints);
            _myActiveAvoidedHints = FilterToActiveAvoidedHints(_myActiveHints);
            _gameTimeLastRefreshedHints = timeId;
            _realTimeLastRefreshedHints = DateTime.Now;
        }

        private static readonly HintStatus[] _desiredHintStatus = { HintStatus.Priority };
        private static readonly HintStatus[] _avoidedHintStatus = { HintStatus.Avoid };

        private static Hint[] FilterToActiveHints(Hint[] hints)
        {
            return hints.Where(x => !x.Found && _archipelago.GetPlayerName(x.FindingPlayer) == _myName).ToArray();
        }

        private static Hint[] FilterToActiveDesiredHints(Hint[] hints)
        {
            return FilterToHintsMatchingStatus(hints, _desiredHintStatus);
        }

        private static Hint[] FilterToActiveAvoidedHints(Hint[] hints)
        {
            return FilterToHintsMatchingStatus(hints, _avoidedHintStatus);
        }

        private static Hint[] FilterToHintsMatchingStatus(Hint[] hints, HintStatus[] statusToMatch)
        {
            return hints.Where(x => statusToMatch.Contains(x.Status)).ToArray();
        }
    }
}
