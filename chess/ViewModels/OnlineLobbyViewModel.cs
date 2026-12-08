using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace chess.ViewModels
{
    public partial class OnlineLobbyViewModel : ObservableObject
    {
        private readonly Action _navigateToCreateRoom;
        private readonly Action _navigateToJoinRoom;
        private readonly Action _navigateBack;

        public OnlineLobbyViewModel(
            Action navigateToCreateRoom,
            Action navigateToJoinRoom,
            Action navigateBack)
        {
            _navigateToCreateRoom = navigateToCreateRoom;
            _navigateToJoinRoom = navigateToJoinRoom;
            _navigateBack = navigateBack;
        }

        [RelayCommand]
        private void CreateRoom()
        {
            _navigateToCreateRoom();
        }

        [RelayCommand]
        private void JoinRoom()
        {
            _navigateToJoinRoom();
        }

        [RelayCommand]
        private void Back()
        {
            _navigateBack();
        }
    }
}
