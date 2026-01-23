using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;


namespace WindowsFormsApp13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_3(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_4(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_5(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button26_Click(object sender, EventArgs e)
        {
            StringBuilder legenda = new StringBuilder();
            legenda.AppendLine("📘 **LEGENDA DE STATUS**");
            legenda.AppendLine();
            legenda.AppendLine("🟢 - Produto Ativo / Em Estoque");
            legenda.AppendLine("🟡 - Produto em Reposição / Em Cotação");
            legenda.AppendLine("🔴 - Produto Inativo / Fora de Linha");
            legenda.AppendLine("🔵 - Produto Novo / Recém-Adicionado");
            legenda.AppendLine();
            legenda.AppendLine("💡 Cores utilizadas para indicar o estado atual dos produtos listados na tabela.");

            MessageBox.Show(legenda.ToString(), "Legenda de Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button25_Click(object sender, EventArgs e)
        {
            // Localiza o DataGridView
            DataGridView dgv = this.Controls.Find("dataGridView1", true).FirstOrDefault() as DataGridView;

            if (dgv == null)
            {
                MessageBox.Show("Tabela (DataGridView) não encontrada.", "Erro");
                return;
            }

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Não há produtos para enviar no e-mail.", "Aviso");
                return;
            }

            // Monta o corpo do e-mail
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("💼 *Resumo da Solicitação de Compras*");
            sb.AppendLine("======================================");
            sb.AppendLine();

            double totalGeral = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                string cod = row.Cells[1].Value?.ToString();
                string desc = row.Cells[2].Value?.ToString();
                string valor = row.Cells[4].Value?.ToString();
                string qtd = row.Cells[5].Value?.ToString();
                string total = row.Cells[6].Value?.ToString();

                sb.AppendLine($"📦 {desc} ({cod})");
                sb.AppendLine($"   Valor Unitário: R$ {valor} | Quantidade: {qtd} | Total: R$ {total}");
                sb.AppendLine();

                if (double.TryParse(total, out double soma))
                    totalGeral += soma;
            }

            sb.AppendLine("======================================");
            sb.AppendLine($"💰 *Total Geral:* R$ {totalGeral:N2}");
            sb.AppendLine();
            sb.AppendLine($"📅 Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine("Enviado automaticamente pelo sistema de solicitações.");

            // Abre o programa de e-mail padrão com o corpo preenchido
            string assunto = Uri.EscapeDataString("Solicitação de Compras - Resumo");
            string corpo = Uri.EscapeDataString(sb.ToString());

            string mailto = $"mailto:?subject={assunto}&body={corpo}";

            try
            {
                System.Diagnostics.Process.Start(mailto);
            }
            catch
            {
                MessageBox.Show("Não foi possível abrir o cliente de e-mail.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button28_Click(object sender, EventArgs e)
        {
            // Localiza o DataGridView
            DataGridView dgv = this.Controls.Find("dataGridView1", true).FirstOrDefault() as DataGridView;

            if (dgv == null)
            {
                MessageBox.Show("Tabela (DataGridView) não encontrada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verifica se há uma linha selecionada
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma solicitação para negar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirma com o usuário
            DialogResult confirm = MessageBox.Show(
                "Tem certeza que deseja negar esta solicitação?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                // Pega a linha selecionada
                DataGridViewRow linha = dgv.SelectedRows[0];

                // Muda o status (coluna 0) para vermelho 🔴
                linha.Cells[0].Value = "🔴";

                // Mostra mensagem de confirmação
                string produto = linha.Cells[2].Value?.ToString();
                MessageBox.Show($"A solicitação do produto '{produto}' foi negada com sucesso.", "Solicitação Negada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            // Localiza o DataGridView
            DataGridView dgv = this.Controls.Find("dataGridView1", true).FirstOrDefault() as DataGridView;
            TextBox txtPesquisar = this.Controls.Find("txtPesquisar", true).FirstOrDefault() as TextBox;

            if (dgv == null || txtPesquisar == null)
                return;

            string termo = txtPesquisar.Text.ToLower();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                bool visivel = false;

                // Verifica se alguma célula contém o texto digitado
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(termo))
                    {
                        visivel = true;
                        break;
                    }
                }

                // Mostra ou esconde a linha
                row.Visible = visivel;
            }
        }

        private void textBox1_TextChanged_6(object sender, EventArgs e)
        {

        }

        private void button68_Click(object sender, EventArgs e)
        {

        }

        private void button22_Click(object sender, EventArgs e)
        {
            // Dados fixos (simulação de cadastro de produto)
            string codigo = "001.1.006";
            string descricao = "SSD NVMe 1TB TurboDrive";
            double ultimoValorPago = 450.00;
            double valorAtual = 480.00;
            int quantidade = 5;
            string dataCriacao = DateTime.Now.ToString("dd/MM/yyyy");

            double valorTotalItem = valorAtual * quantidade;

            // Mostra o resumo em uma MessageBox
            string resumo = $"📦 Produto adicionado:\n\n" +
                            $"Código: {codigo}\n" +
                            $"Descrição: {descricao}\n" +
                            $"Último Valor Pago: R$ {ultimoValorPago:N2}\n" +
                            $"Valor Atual: R$ {valorAtual:N2}\n" +
                            $"Quantidade: {quantidade}\n" +
                            $"Total: R$ {valorTotalItem:N2}\n" +
                            $"Data: {dataCriacao}";

            MessageBox.Show(resumo, "Novo Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            // Cria janelas personalizadas de entrada
            Form prompt = new Form()
            {
                Width = 350,
                Height = 300,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Alterar Produto",
                StartPosition = FormStartPosition.CenterScreen
            };

            Label lbl1 = new Label() { Left = 20, Top = 20, Text = "Código:" };
            TextBox txt1 = new TextBox() { Left = 130, Top = 20, Width = 180, Text = "001.1.006" };

            Label lbl2 = new Label() { Left = 20, Top = 60, Text = "Descrição:" };
            TextBox txt2 = new TextBox() { Left = 130, Top = 60, Width = 180, Text = "SSD NVMe 1TB TurboDrive" };

            Label lbl3 = new Label() { Left = 20, Top = 100, Text = "Valor Atual (R$):" };
            TextBox txt3 = new TextBox() { Left = 130, Top = 100, Width = 180, Text = "480" };

            Label lbl4 = new Label() { Left = 20, Top = 140, Text = "Quantidade:" };
            TextBox txt4 = new TextBox() { Left = 130, Top = 140, Width = 180, Text = "5" };

            Button confirmar = new Button() { Text = "Confirmar", Left = 100, Width = 100, Top = 200, DialogResult = DialogResult.OK };
            prompt.Controls.AddRange(new Control[] { lbl1, txt1, lbl2, txt2, lbl3, txt3, lbl4, txt4, confirmar });
            prompt.AcceptButton = confirmar;

            if (prompt.ShowDialog() == DialogResult.OK)
            {
                string codigo = txt1.Text;
                string descricao = txt2.Text;
                double.TryParse(txt3.Text, out double valorAtual);
                int.TryParse(txt4.Text, out int qtd);
                double total = valorAtual * qtd;

                MessageBox.Show(
                    $"📝 Produto alterado com sucesso!\n\n" +
                    $"Código: {codigo}\n" +
                    $"Descrição: {descricao}\n" +
                    $"Valor Atual: R$ {valorAtual:N2}\n" +
                    $"Quantidade: {qtd}\n" +
                    $"Total Atualizado: R$ {total:N2}",
                    "Alteração Confirmada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            // Localiza o DataGridView
            DataGridView dgv = this.Controls.Find("dataGridView1", true).FirstOrDefault() as DataGridView;

            if (dgv == null)
            {
                MessageBox.Show("Tabela (DataGridView) não encontrada.", "Erro");
                return;
            }

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Não há produtos para imprimir.", "Aviso");
                return;
            }

            // Cria o documento de impressão
            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.Landscape = true; // imprime em modo paisagem
            printDoc.PrintPage += (s, ev) =>
            {
                int startX = 40;
                int startY = 60;
                int offsetY = 30;

                Font headerFont = new Font("Segoe UI", 12, FontStyle.Bold);
                Font bodyFont = new Font("Segoe UI", 10);

                // Título
                ev.Graphics.DrawString("Relatório de Produtos", headerFont, Brushes.Black, startX, 20);

                // Cabeçalhos das colunas
                string[] headers = { "Status", "Código", "Descrição", "Últ. Valor", "Valor Atual", "Qtd", "Total Item", "Total Solic.", "Data" };
                int[] colWidths = { 60, 80, 180, 90, 90, 50, 100, 100, 100 };

                int currentX = startX;
                for (int i = 0; i < headers.Length; i++)
                {
                    ev.Graphics.DrawString(headers[i], headerFont, Brushes.Black, currentX, startY);
                    currentX += colWidths[i];
                }

                // Dados das linhas
                startY += offsetY;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    currentX = startX;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        string text = row.Cells[i]?.Value?.ToString();
                        ev.Graphics.DrawString(text, bodyFont, Brushes.Black, currentX, startY);
                        currentX += colWidths[i];
                    }
                    startY += offsetY;

                    // Evita sair da página
                    if (startY > ev.MarginBounds.Bottom - 40)
                    {
                        ev.HasMorePages = true;
                        return;
                    }
                }

                ev.HasMorePages = false;
            };

            // Mostra visualização antes de imprimir
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.WindowState = FormWindowState.Maximized;
            preview.ShowDialog();
        }

        private void button27_Click(object sender, EventArgs e)
        {
            // Cria um histórico básico de exemplo
            string historico =
                "📜 HISTÓRICO DE OPERAÇÕES\n\n" +
                "22/01/2026 - Produto 'Mouse Gamer' adicionado\n" +
                "22/01/2026 - Produto 'Teclado' alterado\n" +
                "22/01/2026 - Produto 'Monitor' excluído\n" +
                "22/01/2026 - Produto 'Headset' enviado por e-mail\n\n" +
                "✅ Fim do histórico.";

            // Exibe em uma MessageBox simples
            MessageBox.Show(historico, "Histórico de Ações", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button29_Click(object sender, EventArgs e)
        {
            // Localiza o DataGridView
            DataGridView dgv = this.Controls.Find("dataGridView1", true).FirstOrDefault() as DataGridView;

            if (dgv == null)
            {
                MessageBox.Show("Tabela (DataGridView) não encontrada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Não há produtos para gerar a cotação.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Monta o texto da cotação
            StringBuilder cotacao = new StringBuilder();
            cotacao.AppendLine("💼 COTAÇÃO DE PRODUTOS");
            cotacao.AppendLine("====================================");
            cotacao.AppendLine($"📅 Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}");
            cotacao.AppendLine();

            double totalGeral = 0;

            // Percorre as linhas do DataGridView
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                string codigo = row.Cells[1].Value?.ToString();
                string descricao = row.Cells[2].Value?.ToString();
                string valorUnitario = row.Cells[4].Value?.ToString();
                string quantidade = row.Cells[5].Value?.ToString();
                string total = row.Cells[6].Value?.ToString();

                cotacao.AppendLine($"📦 {descricao} ({codigo})");
                cotacao.AppendLine($"   Valor Unitário: R$ {valorUnitario} | Quantidade: {quantidade} | Total: R$ {total}");
                cotacao.AppendLine();

                if (double.TryParse(total, out double valor))
                    totalGeral += valor;
            }

            cotacao.AppendLine("====================================");
            cotacao.AppendLine($"💰 TOTAL GERAL DA COTAÇÃO: R$ {totalGeral:N2}");
            cotacao.AppendLine();
            cotacao.AppendLine("Assinatura: ___________________________");
            cotacao.AppendLine("Responsável pela Cotação");

            // Exibe o resultado em uma MessageBox
            MessageBox.Show(cotacao.ToString(), "Cotação Gerada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button30_Click(object sender, EventArgs e)
        {
            // Localiza o DataGridView
            DataGridView dgv = this.Controls.Find("dataGridView1", true).FirstOrDefault() as DataGridView;

            if (dgv == null)
            {
                MessageBox.Show("Tabela (DataGridView) não encontrada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Não há produtos para aprovar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirma com o usuário antes de aprovar tudo
            DialogResult confirm = MessageBox.Show(
                "Deseja realmente aprovar todas as cotações listadas?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                int aprovados = 0;

                // Marca todos os produtos como aprovados
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    row.Cells[0].Value = "🟢"; // muda o status
                    aprovados++;
                }

                MessageBox.Show(
                    $"✅ {aprovados} cotações foram aprovadas com sucesso!",
                    "Aprovação Concluída",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }


        private void textBox1_TextChanged_7(object sender, EventArgs e)
        {
            // Acha o DataGridView
            DataGridView dgv = this.Controls.Find("dataGridView1", true).FirstOrDefault() as DataGridView;
            if (dgv == null)
            {
                MessageBox.Show("Tabela (DataGridView) não encontrada.", "Erro");
                return;
            }

            // Pega o texto digitado
            string filtro = textBox1.Text.Trim().ToLower();

            // Se o campo estiver vazio, mostra tudo
            if (string.IsNullOrEmpty(filtro))
            {
                foreach (DataGridViewRow row in dgv.Rows)
                    row.Visible = true;
                return;
            }

            // Filtra linhas com base no texto digitado
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                // Colunas corretas: 1 = código, 2 = descrição
                string codProduto = row.Cells[1].Value?.ToString().ToLower() ?? "";
                string descrProduto = row.Cells[2].Value?.ToString().ToLower() ?? "";

                // Mostra apenas as que contêm o texto digitado
                row.Visible = codProduto.Contains(filtro) || descrProduto.Contains(filtro);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Lista fixa só para exemplo
            var produtos = new List<(string Codigo, string Nome)>
    {
        ("001.1.001", "Mouse Gamer"),
        ("001.1.002", "Teclado"),
        ("001.1.003", "Monitor"),
        ("001.1.004", "Headset"),
        ("001.1.005", "Webcam")
    };

            string termo = textBox2.Text.Trim().ToLower();

            // Se o campo estiver vazio, mostra todos
            if (string.IsNullOrEmpty(termo))
            {
                MessageBox.Show("Digite o código ou nome de um produto para pesquisar.");
                return;
            }

            // Filtra por código ou nome
            var resultado = produtos
                .Where(p => p.Codigo.ToLower().Contains(termo) || p.Nome.ToLower().Contains(termo))
                .ToList();

            if (resultado.Count == 0)
            {
                MessageBox.Show("Nenhum produto encontrado.");
                return;
            }

            // Mostra o(s) produto(s) encontrado(s)
            StringBuilder sb = new StringBuilder();
            foreach (var p in resultado)
            {
                sb.AppendLine($"Código: {p.Codigo}  |  Produto: {p.Nome}");
            }

            MessageBox.Show(sb.ToString(), "Resultado da Pesquisa");
        }
    }
}
