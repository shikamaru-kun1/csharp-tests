namespace ProgressBarTest;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        // Define o tamanho da janela principal
        this.Text = "Painel de Testes";
        this.Width = 400;
        this.Height = 300;
        this.StartPosition = FormStartPosition.CenterScreen;

        // Criar botões para testar
        Button btnHash = new Button { Text = "Gerar Hash", Top = 20, Left = 20, Width = 150 };
        Button btnProgresso = new Button { Text = "Barra %", Top = 60, Left = 20, Width = 150 };
        Button btnLoading = new Button { Text = "Loading Windows", Top = 100, Left = 20, Width = 150 };
        Button btnCursor = new Button { Text = "Círculo Azul", Top = 140, Left = 20, Width = 150 };

        // Eventos dos botões
        btnHash.Click += (s, e) => MessageBox.Show($"Hash: {GerarHashAlfanumerico()}");
        btnProgresso.Click += async (s, e) => await MostrarProgresso();
        btnLoading.Click += async (s, e) => await MostrarLoadingInfinito();
        btnCursor.Click += async (s, e) => await TestarCursor();

        this.Controls.AddRange(new Control[] { btnHash, btnProgresso, btnLoading, btnCursor });
    }

    private string GerarHashAlfanumerico()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789/+";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 4).Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private async Task MostrarProgresso()
    {
        Form f = new Form { Width = 300, Height = 120, Text = "Progresso", StartPosition = FormStartPosition.CenterScreen };
        Label lbl = new Label { Text = "Aguarde... 0%", Top = 20, Left = 20, Width = 250 };
        ProgressBar pb = new ProgressBar { Top = 45, Left = 20, Width = 240, Minimum = 0, Maximum = 100 };
        f.Controls.AddRange(new Control[] { lbl, pb });
        
        f.Show();
        for (int i = 0; i <= 100; i += 10)
        {
            pb.Value = i;
            lbl.Text = $"Por favor, aguarde... {i}%";
            await Task.Delay(400); // Simula trabalho
        }
        f.Close();
    }

    private async Task MostrarLoadingInfinito()
    {
        Form f = new Form { Width = 300, Height = 120, Text = "Aguarde", StartPosition = FormStartPosition.CenterScreen };
        Label lbl = new Label { Text = "A sincronizar...", Top = 20, Left = 20, Width = 250 };
        ProgressBar pb = new ProgressBar { Top = 45, Left = 20, Width = 240, Style = ProgressBarStyle.Marquee, MarqueeAnimationSpeed = 30 };
        f.Controls.AddRange(new Control[] { lbl, pb });

        f.Show();
        await Task.Delay(4000); // Simula 4 segundos de espera
        f.Close();
    }

    private async Task TestarCursor()
    {
        this.Cursor = Cursors.WaitCursor; // Activa círculo azul
        await Task.Delay(4000);
        this.Cursor = Cursors.Default;   // Volta ao normal
    }
}
