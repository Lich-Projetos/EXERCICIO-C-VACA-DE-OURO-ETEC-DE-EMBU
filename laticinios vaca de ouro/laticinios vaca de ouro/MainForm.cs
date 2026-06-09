/*
 * Created by SharpDevelop.
 * User: jeanc
 * Date: 08/06/2026
 * Time: 21:14
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace laticinios_vaca_de_ouro
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		
		string[] nomes = new string[20];
        string[] enderecos = new string[20];
        int indiceAtual = 0;
		
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{
			
 			// Verifica se o índice está dentro do limite de 20 posições (0 a 19)
            if (indiceAtual < 20)
            {
                // Armazena os textos das caixas nos vetores
                nomes[indiceAtual] = textBox1.Text;
                enderecos[indiceAtual] = textBox2.Text;

                // Mostra no ListBox
                LISTA.Items.Add("Pos: " + indiceAtual + " | " + nomes[indiceAtual] + " - " + enderecos[indiceAtual]);

                // Prepara para o próximo cadastro
                indiceAtual++;

                // Limpa textBox1 e textBox2
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus(); // Volta a piscar na primeira caixa
            }
            else
            {
                MessageBox.Show("Atenção: Limite máximo de 20 clientes atingido!", "Lista Cheia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
			
			
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		void TextBox1TextChanged(object sender, EventArgs e)
		{
	
		}
		void Button2Click(object sender, EventArgs e)
		{
				try
            {
                // Lê o número digitado no textBox3
                int posicaoDesejada = int.Parse(textBox3.Text);

                // Garante que o usuário digitou de 0 a 19
                if (posicaoDesejada >= 0 && posicaoDesejada < 20)
                {
                    // Verifica se a posição escolhida já tem algum nome gravado
                    if (!string.IsNullOrEmpty(nomes[posicaoDesejada]))
                    {
                        // Exibe o resultado no label1
                        label1.Text = "Resultado:\nNome: " + nomes[posicaoDesejada] + "\nEndereço: " + enderecos[posicaoDesejada];
                    }
                    else
                    {
                        label1.Text = "Resultado: Posição " + posicaoDesejada + " está vazia.";
                    }
                }
                else
                {
                    MessageBox.Show("Erro: Digite uma posição entre 0 e 19.", "Posição Inválida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Erro: Digite apenas números inteiros no campo de busca.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        			
		}
		void PictureBox1Click(object sender, EventArgs e)
		{
	
		}
		void TextBox3TextChanged(object sender, EventArgs e)
		{
	
		}
	}
}
