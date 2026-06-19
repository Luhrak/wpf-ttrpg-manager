using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Services.MessageBus;

namespace De.HsFlensburg.ClientApp002.Ui.Desktop.MessageBusLogic {
    class MessageListener {
        public bool BindableProperty => true; 
        public MessageListener() {
            InitMessenger();
        }

        private CharacterWindow currentCharacterWindow;
        private GroupWindow currentGroupWindow;
        private NewCharacterWindow currentNewCharacterWindow;
        private NewFolkWindow currentNewFolkWindow;
        private NewRoleWindow currentNewRoleWindow;
        private NewGroupWindow currentNewGroupWindow;
        private EditCharacterWindow currentEditCharacterWindow;
        private EditGroupWindow currentEditGroupWindow;


        private void InitMessenger() {
            ServiceBus.Instance.Register<OpenCharacterWindowMessage>(this, OpenCharacterWindow);
            ServiceBus.Instance.Register<OpenGroupWindowMessage>(this, OpenGroupWindow);
            ServiceBus.Instance.Register<OpenNewCharacterWindowMessage>(this, OpenNewCharacterWindow);
            ServiceBus.Instance.Register<OpenNewFolkWindowMessage>(this, OpenNewFolkWindow);
            ServiceBus.Instance.Register<OpenNewRoleWindowMessage>(this, OpenNewRoleWindow);
            ServiceBus.Instance.Register<OpenNewGroupWindowMessage>(this, OpenNewGroupWindow);
            ServiceBus.Instance.Register<OpenEditCharacterWindowMessage>(this, OpenEditCharacterWindow);
            ServiceBus.Instance.Register<OpenEditGroupWindowMessage>(this, OpenEditGroupWindow);

            ServiceBus.Instance.Register<CloseCharacterWindowMessage>(this, CloseCharacterWindow);
            ServiceBus.Instance.Register<CloseGroupWindowMessage>(this, CloseGroupWindow);
            ServiceBus.Instance.Register<CloseNewCharacterWindowMessage>(this, CloseNewCharacterWindow);
            ServiceBus.Instance.Register<CloseNewFolkWindowMessage>(this, CloseNewFolkWindow);
            ServiceBus.Instance.Register<CloseNewRoleWindowMessage>(this, CloseNewRoleWindow);
            ServiceBus.Instance.Register<CloseNewGroupWindowMessage>(this, CloseNewGroupWindow);
            ServiceBus.Instance.Register<CloseEditCharacterWindowMessage>(this, CloseEditCharacterWindow);
            ServiceBus.Instance.Register<CloseEditGroupWindowMessage>(this, CloseEditGroupWindow);
        }

        private void OpenCharacterWindow() {
            currentCharacterWindow = new CharacterWindow();
            currentCharacterWindow.ShowDialog();
        }
        private void OpenGroupWindow() {
            currentGroupWindow = new GroupWindow();
            currentGroupWindow.ShowDialog();
        }
        private void OpenNewCharacterWindow() {
            currentNewCharacterWindow = new NewCharacterWindow();
            currentNewCharacterWindow.ShowDialog();
        }
        private void OpenNewFolkWindow() {
            currentNewFolkWindow = new NewFolkWindow();
            currentNewFolkWindow.ShowDialog();
        }
        private void OpenNewRoleWindow() {
            currentNewRoleWindow = new NewRoleWindow();
            currentNewRoleWindow.ShowDialog();
        }
        private void OpenNewGroupWindow() {
            currentNewGroupWindow = new NewGroupWindow();
            currentNewGroupWindow.ShowDialog();
        }
        private void OpenEditCharacterWindow() {
            currentEditCharacterWindow = new EditCharacterWindow();
            currentEditCharacterWindow.ShowDialog();
        }
        private void OpenEditGroupWindow() {
            currentEditGroupWindow = new EditGroupWindow();
            currentEditGroupWindow.ShowDialog();
        }


        private void CloseCharacterWindow() {
            currentCharacterWindow.Close();
            currentCharacterWindow = null;
        }
        private void CloseGroupWindow() {
            currentGroupWindow = null;
            currentGroupWindow.Close();
        }
        private void CloseNewCharacterWindow() {
            currentNewCharacterWindow.Close();
            currentNewCharacterWindow = null;
        }
        private void CloseNewFolkWindow() {
            currentNewFolkWindow.Close();
            currentNewFolkWindow = null;
        }
        private void CloseNewRoleWindow() {
            currentNewRoleWindow.Close();
            currentNewRoleWindow = null;
        }
        private void CloseNewGroupWindow() {
            currentNewGroupWindow.Close();
            currentNewGroupWindow = null;
        }
        private void CloseEditCharacterWindow() {
            currentEditCharacterWindow.Close();
            currentEditCharacterWindow = null;
        }
        private void CloseEditGroupWindow() {
            currentEditGroupWindow.Close();
            currentEditGroupWindow = null;
        }
    }
}
