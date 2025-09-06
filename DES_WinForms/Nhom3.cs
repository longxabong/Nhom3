// Nhom3.cs - Full WinForms + DES logic
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DES_Encryption
{
    public class Nhom3 : Form
    {
        // ===== Controls =====
        private TextBox txtM;
        private TextBox txtK;
        private RadioButton rbEncrypt;
        private RadioButton rbDecrypt;
        private Button btnSubmit;
        private Button btnSinhKhoa;
        private TextBox txtResult;
        private DataGridView dgvKeys;
        private DataGridView dgvLR;
        private Label lblTitle;
        private Label lblNhapM;
        private Label lblNhapK;
        private GroupBox gbMode;
        private Label lblKetQua;

        public Nhom3()
        {
            InitializeComponent();
        }

        // ===== DES TABLES =====
        static readonly int[] IP = {58,50,42,34,26,18,10,2,60,52,44,36,28,20,12,4,
                                    62,54,46,38,30,22,14,6,64,56,48,40,32,24,16,8,
                                    57,49,41,33,25,17,9,1,59,51,43,35,27,19,11,3,
                                    61,53,45,37,29,21,13,5,63,55,47,39,31,23,15,7};

        static readonly int[] IP_INV = {40,8,48,16,56,24,64,32,39,7,47,15,55,23,63,31,
                                        38,6,46,14,54,22,62,30,37,5,45,13,53,21,61,29,
                                        36,4,44,12,52,20,60,28,35,3,43,11,51,19,59,27,
                                        34,2,42,10,50,18,58,26,33,1,41,9,49,17,57,25};

        static readonly int[] E = {32,1,2,3,4,5,4,5,6,7,8,9,8,9,10,11,12,13,12,13,
                                   14,15,16,17,16,17,18,19,20,21,20,21,22,23,24,25,
                                   24,25,26,27,28,29,28,29,30,31,32,1};

        static readonly int[] P = {16,7,20,21,29,12,28,17,1,15,23,26,5,18,31,10,
                                   2,8,24,14,32,27,3,9,19,13,30,6,22,11,4,25};

        static readonly int[] PC1 = {57,49,41,33,25,17,9,1,58,50,42,34,26,18,10,2,59,51,43,35,27,19,11,3,60,52,44,36,
                                     63,55,47,39,31,23,15,7,62,54,46,38,30,22,14,6,61,53,45,37,29,21,13,5,28,20,12,4};

        static readonly int[] PC2 = {14,17,11,24,1,5,3,28,15,6,21,10,23,19,12,4,26,8,16,7,27,20,13,2,41,52,31,37,47,55,
                                     30,40,51,45,33,48,44,49,39,56,34,53,46,42,50,36,29,32};

        static readonly int[] SHIFTS = {1,1,2,2,2,2,2,2,1,2,2,2,2,2,2,1};

        static readonly int[,,] S = new int[8, 4, 16]
        {
            { {14,4,13,1,2,15,11,8,3,10,6,12,5,9,0,7},
              {0,15,7,4,14,2,13,1,10,6,12,11,9,5,3,8},
              {4,1,14,8,13,6,2,11,15,12,9,7,3,10,5,0},
              {15,12,8,2,4,9,1,7,5,11,3,14,10,0,6,13}},
            { {15,1,8,14,6,11,3,4,9,7,2,13,12,0,5,10},
              {3,13,4,7,15,2,8,14,12,0,1,10,6,9,11,5},
              {0,14,7,11,10,4,13,1,5,8,12,6,9,3,2,15},
              {13,8,10,1,3,15,4,2,11,6,7,12,0,5,14,9}},
            { {10,0,9,14,6,3,15,5,1,13,12,7,11,4,2,8},
              {13,7,0,9,3,4,6,10,2,8,5,14,12,11,15,1},
              {13,6,4,9,8,15,3,0,11,1,2,12,5,10,14,7},
              {1,10,13,0,6,9,8,7,4,15,14,3,11,5,2,12}},
            { {7,13,14,3,0,6,9,10,1,2,8,5,11,12,4,15},
              {13,8,11,5,6,15,0,3,4,7,2,12,1,10,14,9},
              {10,6,9,0,12,11,7,13,15,1,3,14,5,2,8,4},
              {3,15,0,6,10,1,13,8,9,4,5,11,12,7,2,14}},
            { {2,12,4,1,7,10,11,6,8,5,3,15,13,0,14,9},
              {14,11,2,12,4,7,13,1,5,0,15,10,3,9,8,6},
              {4,2,1,11,10,13,7,8,15,9,12,5,6,3,0,14},
              {11,8,12,7,1,14,2,13,6,15,0,9,10,4,5,3}},
            { {12,1,10,15,9,2,6,8,0,13,3,4,14,7,5,11},
              {10,15,4,2,7,12,9,5,6,1,13,14,0,11,3,8},
              {9,14,15,5,2,8,12,3,7,0,4,10,1,13,11,6},
              {4,3,2,12,9,5,15,10,11,14,1,7,6,0,8,13}},
            { {4,11,2,14,15,0,8,13,3,12,9,7,5,10,6,1},
              {13,0,11,7,4,9,1,10,14,3,5,12,2,15,8,6},
              {1,4,11,13,12,3,7,14,10,15,6,8,0,5,9,2},
              {6,11,13,8,1,4,10,7,9,5,0,15,14,2,3,12}},
            { {13,2,8,4,6,15,11,1,10,9,3,14,5,0,12,7},
              {1,15,13,8,10,3,7,4,12,5,6,11,0,14,9,2},
              {7,11,4,1,9,12,14,2,0,6,10,13,15,3,5,8},
              {2,1,14,7,4,10,8,13,15,12,9,0,3,5,6,11}}
        };

        // ===== Bit helpers =====
        static List<int> HexToBits(string hex, int size)
        {
            hex = (hex ?? "").Trim().ToUpper();
            if (hex.Length * 4 < size) hex = hex.PadLeft(size / 4, '0');
            var bits = new List<int>(size);
            foreach (char c in hex)
            {
                int v = Convert.ToInt32(c.ToString(), 16);
                for (int i = 3; i >= 0; i--)
                    bits.Add((v >> i) & 1);
            }
            // ensure exact size
            if (bits.Count > size) bits = bits.Skip(bits.Count - size).ToList();
            return bits;
        }

        static string BitsToHex(List<int> bits)
        {
            if (bits.Count % 4 != 0)
                bits = Enumerable.Repeat(0, 4 - (bits.Count % 4)).Concat(bits).ToList();
            int nibbles = bits.Count / 4;
            char[] outHex = new char[nibbles];
            for (int i = 0; i < nibbles; i++)
            {
                int v = (bits[i*4] << 3) | (bits[i*4+1] << 2) | (bits[i*4+2] << 1) | bits[i*4+3];
                outHex[i] = v.ToString("X")[0];
            }
            return new string(outHex);
        }

        static List<int> Permute(List<int> input, int[] table)
            => table.Select(i => input[i - 1]).ToList();

        static List<int> LeftRotate(List<int> lst, int n)
            => lst.Skip(n).Concat(lst.Take(n)).ToList();

        static List<int> XOR(List<int> a, List<int> b)
            => a.Zip(b, (x, y) => x ^ y).ToList();

        static List<int> SBox(List<int> input48)
        {
            var output = new List<int>(32);
            for (int i = 0; i < 8; i++)
            {
                var block = input48.Skip(i * 6).Take(6).ToList();
                int row = (block[0] << 1) | block[5];
                int col = (block[1] << 3) | (block[2] << 2) | (block[3] << 1) | block[4];
                int val = S[i, row, col];
                for (int k = 3; k >= 0; k--) output.Add((val >> k) & 1);
            }
            return output;
        }

        static List<int> F(List<int> R, List<int> K)
        {
            var ER = Permute(R, E);
            var x = XOR(ER, K);
            var sboxed = SBox(x);
            return Permute(sboxed, P);
        }

        static List<List<int>> GenerateSubkeys(string keyHex)
        {
            var keyBits = HexToBits(keyHex, 64);
            var key56 = Permute(keyBits, PC1);
            var C = key56.Take(28).ToList();
            var D = key56.Skip(28).Take(28).ToList();
            var subkeys = new List<List<int>>(16);

            foreach (int shift in SHIFTS)
            {
                C = LeftRotate(C, shift);
                D = LeftRotate(D, shift);
                var CD = C.Concat(D).ToList();
                subkeys.Add(Permute(CD, PC2));
            }
            return subkeys;
        }

        static (string cipher, List<string> subkeysHex, List<(string L, string R)> trace) DESEncrypt(string plainHex, string keyHex)
        {
            var subkeys = GenerateSubkeys(keyHex);
            var blockBits = HexToBits(plainHex, 64);
            var B = Permute(blockBits, IP);
            var L = B.Take(32).ToList();
            var R = B.Skip(32).ToList();

            var trace = new List<(string, string)>(17);
            trace.Add((BitsToHex(L), BitsToHex(R)));

            for (int i = 0; i < 16; i++)
            {
                var f_out = F(R, subkeys[i]);
                var newL = R;
                var newR = XOR(L, f_out);
                L = newL;
                R = newR;
                trace.Add((BitsToHex(L), BitsToHex(R)));
            }

            var preoutput = R.Concat(L).ToList();
            var cipherBits = Permute(preoutput, IP_INV);
            string cipherHex = BitsToHex(cipherBits).PadLeft(16, '0');

            var subkeysHex = subkeys.Select(k => BitsToHex(k).PadLeft(12, '0')).ToList();

            return (cipherHex, subkeysHex, trace);
        }

        static string DESDecrypt(string cipherHex, string keyHex)
        {
            var subkeys = GenerateSubkeys(keyHex);
            subkeys.Reverse();

            var blockBits = HexToBits(cipherHex, 64);
            var B = Permute(blockBits, IP);
            var L = B.Take(32).ToList();
            var R = B.Skip(32).ToList();

            for (int i = 0; i < 16; i++)
            {
                var f_out = F(R, subkeys[i]);
                var newL = R;
                var newR = XOR(L, f_out);
                L = newL;
                R = newR;
            }

            var preoutput = R.Concat(L).ToList();
            var plainBits = Permute(preoutput, IP_INV);
            return BitsToHex(plainBits).PadLeft(16, '0');
        }

        // ===== Events =====
        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            string M = txtM.Text.Trim();
            string K = txtK.Text.Trim();
            if (!IsHex64(M) || !IsHex64(K))
            {
                MessageBox.Show("Vui lòng nhập 16 hex (64-bit) cho M và K (0-9, A-F).",
                                "Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbEncrypt.Checked)
            {
                var (cipher, subkeys, trace) = DESEncrypt(M, K);
                txtResult.Text = cipher;

                dgvKeys.Rows.Clear();
                for (int i = 0; i < subkeys.Count; i++)
                    dgvKeys.Rows.Add(i + 1, subkeys[i]);

                dgvLR.Rows.Clear();
                for (int i = 0; i < trace.Count; i++)
                    dgvLR.Rows.Add(i, trace[i].Item1, trace[i].Item2);
            }
            else
            {
                string plain = DESDecrypt(M, K);
                txtResult.Text = plain;
            }
        }

        private void BtnSinhKhoa_Click(object? sender, EventArgs e)
        {
            string K = txtK.Text.Trim();
            if (!IsHex64(K))
            {
                MessageBox.Show("Vui lòng nhập 16 hex (64-bit) cho K.", "Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var subkeys = GenerateSubkeys(K).Select(k => BitsToHex(k).PadLeft(12, '0')).ToList();
            dgvKeys.Rows.Clear();
            for (int i = 0; i < subkeys.Count; i++)
                dgvKeys.Rows.Add(i + 1, subkeys[i]);
        }

        private static bool IsHex64(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            s = s.Trim();
            if (s.Length != 16) return false;
            return s.All(c => "0123456789abcdefABCDEF".IndexOf(c) >= 0);
        }

        // ===== Designer =====
        private void InitializeComponent()
        {
            this.Text = "DES_Encryption";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1220, 640);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            lblTitle = new Label()
            {
                Text = "DEMO MÃ HÓA DES",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(200, 20)
            };
            this.Controls.Add(lblTitle);

            // Nhập M
            lblNhapM = new Label()
            {
                Text = "Nhập bản rõ M",
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(30, 110)
            };
            this.Controls.Add(lblNhapM);

            txtM = new TextBox()
            {
                Location = new Point(230, 110),
                Size = new Size(340, 32),
                Font = new Font("Consolas", 12F),
                Text = "133457799BBCDFF1".Substring(0, 16)
            };
            this.Controls.Add(txtM);

            // Nhập K
            lblNhapK = new Label()
            {
                Text = "Nhập khóa K:",
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(30, 165)
            };
            this.Controls.Add(lblNhapK);

            txtK = new TextBox()
            {
                Location = new Point(230, 165),
                Size = new Size(340, 32),
                Font = new Font("Consolas", 12F),
                Text = "133457799BBCDFF1".Substring(0, 16)
            };
            this.Controls.Add(txtK);

            // Mode
            gbMode = new GroupBox()
            {
                Location = new Point(230, 210),
                Size = new Size(340, 55)
            };
            rbEncrypt = new RadioButton()
            {
                Text = "Mã hóa",
                Location = new Point(15, 22),
                Checked = true
            };
            rbDecrypt = new RadioButton()
            {
                Text = "Giải mã",
                Location = new Point(120, 22)
            };
            gbMode.Controls.Add(rbEncrypt);
            gbMode.Controls.Add(rbDecrypt);
            this.Controls.Add(gbMode);

            // Buttons
            btnSubmit = new Button()
            {
                Text = "Submit",
                Location = new Point(230, 275),
                Size = new Size(120, 36)
            };
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);

            btnSinhKhoa = new Button()
            {
                Text = "Sinh Khóa",
                Location = new Point(380, 275),
                Size = new Size(120, 36)
            };
            btnSinhKhoa.Click += BtnSinhKhoa_Click;
            this.Controls.Add(btnSinhKhoa);

            // Kết quả
            lblKetQua = new Label()
            {
                Text = "Kết quả:",
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                Location = new Point(30, 340)
            };
            this.Controls.Add(lblKetQua);

            txtResult = new TextBox()
            {
                Location = new Point(230, 345),
                Size = new Size(340, 34),
                Font = new Font("Consolas", 12F)
            };
            this.Controls.Add(txtResult);

            // DataGrid subkeys
            dgvKeys = new DataGridView()
            {
                Location = new Point(600, 110),
                Size = new Size(350, 480),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvKeys.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "i", Width = 40, FillWeight = 20 });
            dgvKeys.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Ki" });
            this.Controls.Add(dgvKeys);

            // DataGrid L/R trace
            dgvLR = new DataGridView()
            {
                Location = new Point(970, 110),
                Size = new Size(230, 480),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvLR.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "i", Width = 40, FillWeight = 20 });
            dgvLR.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "K Left" });
            dgvLR.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "K Right" });
            this.Controls.Add(dgvLR);
        }
    }
}
