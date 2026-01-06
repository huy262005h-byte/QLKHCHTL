using BLL.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GUI_QLKH.ViewModels
{
    public class ChatViewModel : BaseViewModel
    {
        private readonly AIService _aiService;
        private string _currentMessage;
        private bool _isThinking;

        public ObservableCollection<ChatMessage> Messages { get; set; }

        public string CurrentMessage
        {
            get => _currentMessage;
            set { _currentMessage = value; OnPropertyChanged(); }
        }

        public bool IsThinking
        {
            get => _isThinking;
            set { _isThinking = value; OnPropertyChanged(); }
        }

        public ICommand SendMessageCommand { get; }
        public ICommand CloseChatCommand { get; set; } // To be bound by parent

        public ChatViewModel()
        {
            _aiService = new AIService();
            Messages = new ObservableCollection<ChatMessage>();
            SendMessageCommand = new RelayCommand(async _ => await ExecuteSendMessage());
            
            // Initial greeting
            Messages.Add(new ChatMessage { Content = "Chào bạn! Tôi là trợ lý ảo AI. Bạn cần hỗ trợ gì không?", IsUser = false });
        }

        private async Task ExecuteSendMessage()
        {
            if (string.IsNullOrWhiteSpace(CurrentMessage)) return;

            var userMsg = CurrentMessage;
            CurrentMessage = ""; // Clear input

            // Add User Message
            Messages.Add(new ChatMessage { Content = userMsg, IsUser = true });

            // AI Thinking
            IsThinking = true;

            // Get AI Response
            var response = await _aiService.GetAIResponse(userMsg);

            IsThinking = false;
            Messages.Add(new ChatMessage { Content = response, IsUser = false });
        }
    }

    public class ChatMessage
    {
        public string Content { get; set; }
        public bool IsUser { get; set; }
    }
}
