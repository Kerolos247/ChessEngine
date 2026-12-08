using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using chess.Models;
using chess.Services;

namespace chess.ViewModels
{
    public partial class UserDashboardViewModel : ObservableObject
    {
        private const int MatchesPageSize = 20;

        private readonly Action _navigateToPuzzle;
        private readonly Action? _scrollToTop;

        private int _currentPage = 1;
        private int _totalPages = 1;

        [ObservableProperty]
        private string _welcomeTitle = "PLAYER DASHBOARD";

        [ObservableProperty]
        private string _totalMatchesText = "0";

        [ObservableProperty]
        private string _totalPuzzlesText = "0";

        [ObservableProperty]
        private IReadOnlyList<MatchResponseDto> _matches = Array.Empty<MatchResponseDto>();

        [ObservableProperty]
        private bool _hasNoMatches;

        [ObservableProperty]
        private string _pageInfoText = "Page 1 of 1";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PrevPageCommand))]
        private bool _canGoPrevious;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
        private bool _canGoNext;

        public UserDashboardViewModel(Action navigateToPuzzle, Action? scrollToTop = null)
        {
            _navigateToPuzzle = navigateToPuzzle;
            _scrollToTop = scrollToTop;
        }

        public async Task LoadDashboardDataAsync()
        {
            _currentPage = 1;
            string username = BackendService.Instance.CurrentUsername ?? "Grandmaster";
            WelcomeTitle = $"WELCOME, {username.ToUpperInvariant()}";

            var matchesTask = BackendService.Instance.GetUserMatchesPagedAsync(_currentPage, MatchesPageSize);
            var puzzlesTask = BackendService.Instance.GetSolvedPuzzlesAsync();

            await Task.WhenAll(matchesTask, puzzlesTask);

            var pagedMatches = matchesTask.Result;
            var puzzles = puzzlesTask.Result;

            TotalMatchesText = pagedMatches.TotalCount.ToString();
            TotalPuzzlesText = puzzles.Count.ToString();

            ApplyMatchesPage(pagedMatches);
        }

        private async Task LoadMatchesPageAsync(int pageNumber)
        {
            CanGoPrevious = false;
            CanGoNext = false;

            var pagedMatches = await BackendService.Instance.GetUserMatchesPagedAsync(pageNumber, MatchesPageSize);
            TotalMatchesText = pagedMatches.TotalCount.ToString();
            ApplyMatchesPage(pagedMatches);
            _scrollToTop?.Invoke();
        }

        private void ApplyMatchesPage(PagedMatchesResponseDto pagedMatches)
        {
            _currentPage = pagedMatches.PageNumber;
            _totalPages = pagedMatches.TotalPages < 1 ? 1 : pagedMatches.TotalPages;

            Matches = pagedMatches.Items;
            HasNoMatches = pagedMatches.TotalCount == 0;

            PageInfoText = $"Page {_currentPage} of {_totalPages}";
            CanGoPrevious = pagedMatches.HasPreviousPage;
            CanGoNext = pagedMatches.HasNextPage;
        }

        [RelayCommand(CanExecute = nameof(CanGoPrevious))]
        private async Task PrevPageAsync()
        {
            if (_currentPage > 1)
            {
                await LoadMatchesPageAsync(_currentPage - 1);
            }
        }

        [RelayCommand(CanExecute = nameof(CanGoNext))]
        private async Task NextPageAsync()
        {
            if (_currentPage < _totalPages)
            {
                await LoadMatchesPageAsync(_currentPage + 1);
            }
        }

        [RelayCommand]
        private void PlayNewPuzzle()
        {
            _navigateToPuzzle();
        }
    }
}
