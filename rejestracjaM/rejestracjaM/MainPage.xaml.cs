namespace rejestracjaM
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void rejestruj(object sender, EventArgs e)
        {
            int i = 0;
            bool czyMalpa = false;
            
                while (email.Text[i] != '@')
                {
                    i++;
                }
                if (i <= email.Text.Length) czyMalpa = true;
                if (!czyMalpa)
                {
                    komunikaty.Text += "Nieprawidłowy adres e-mail";
                }
                else if (haslo1.Text != haslo2.Text)
                {
                    komunikaty.Text += "Hasła się różnią";
                }
                else komunikaty.Text += "Witaj " + email.Text;
            
        }
    }

}
