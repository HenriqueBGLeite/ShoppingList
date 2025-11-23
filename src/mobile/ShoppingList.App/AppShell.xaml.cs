namespace ShoppingList.App
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // TODO - validar usuário logado
            if (false)
                ShellShoppingListApp.CurrentItem = DashboardSection;
            else
                ShellShoppingListApp.CurrentItem = OnBoardingSection;
        }
    }
}
